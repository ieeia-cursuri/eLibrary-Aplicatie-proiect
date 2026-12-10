using ELibrary.Core.Security;
using Oracle.ManagedDataAccess.Client;

namespace ELibrary.Data;

/// <summary>Rezultatul unei autentificari.</summary>
public enum SignInStatus
{
    Success,
    WrongCredentials,   // utilizator inexistent, parola gresita sau cont inactiv: acelasi raspuns
    Locked              // prea multe incercari gresite la rand
}

public record SignInResult(SignInStatus Status, SignedInUser? User = null)
{
    public string Message => Status switch
    {
        SignInStatus.Success => $"Bun venit, {User!.FullName}!",
        SignInStatus.Locked => $"Contul este blocat după {AuthenticationRepository.MaxFailedAttempts} încercări greșite. " +
                               "Cereți deblocarea unui administrator.",
        _ => "Numele de utilizator sau parola nu sunt corecte."
    };
}

/// <summary>Autentificarea utilizatorilor aplicatiei (tabela utilizatori, Lucrarea 12).</summary>
public class AuthenticationRepository(ConnectionFactory database)
{
    /// <summary>Dupa atatea parole gresite la rand, contul se blocheaza.</summary>
    public const int MaxFailedAttempts = 5;

    public async Task<SignInResult> SignInAsync(string userName, string password,
                                                CancellationToken cancellationToken = default)
    {
        using OracleConnection connection = await database.OpenAsync(cancellationToken).ConfigureAwait(false);
        using OracleCommand command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT u.pk_utilizator, u.nume_utilizator, u.hash_parola, u.rol, u.activ, u.incercari_esuate,
                   u.pk_bibliotecar, b.nume || ' ' || b.prenume AS nume_complet
            FROM   utilizatori u
            JOIN   bibliotecari b ON b.pk_bibliotecar = u.pk_bibliotecar
            WHERE  u.nume_utilizator = LOWER(TRIM(:nume))
            """;
        command.Parameters.Add("nume", OracleDbType.Varchar2).Value = userName;

        SignedInUser? user = null;
        string storedHash = PasswordHasher.DummyHash;
        bool active = false;
        int failedAttempts = 0;
        using (var reader = (OracleDataReader)await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
        {
            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                user = new SignedInUser(
                    reader.GetInt("pk_utilizator"),
                    reader.GetString("nume_utilizator"),
                    reader.GetInt("pk_bibliotecar"),
                    reader.GetString("nume_complet"),
                    Roles.FromCode(reader.GetString("rol")));
                storedHash = reader.GetString("hash_parola");
                active = reader.GetInt("activ") == 1;
                failedAttempts = reader.GetInt("incercari_esuate");
            }
        }

        // PBKDF2 tine procesorul ocupat ~0,5 s: il rulam pe un fir din thread pool (Task.Run),
        // nu pe firul ferestrei. Pentru un utilizator inexistent verificam hash-ul "fals",
        // ca raspunsul sa dureze la fel.
        bool passwordOk = await Task.Run(() => PasswordHasher.Verify(password, storedHash), cancellationToken)
                                    .ConfigureAwait(false);

        if (user is null || !active) return new SignInResult(SignInStatus.WrongCredentials);
        if (failedAttempts >= MaxFailedAttempts) return new SignInResult(SignInStatus.Locked);

        command.Parameters.Clear();
        command.Parameters.Add("id", OracleDbType.Int32).Value = user.Id;
        if (!passwordOk)
        {
            command.CommandText = "UPDATE utilizatori SET incercari_esuate = incercari_esuate + 1 WHERE pk_utilizator = :id";
            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            return new SignInResult(failedAttempts + 1 >= MaxFailedAttempts ? SignInStatus.Locked : SignInStatus.WrongCredentials);
        }

        command.CommandText = "UPDATE utilizatori SET incercari_esuate = 0, ultima_autentificare = SYSDATE WHERE pk_utilizator = :id";
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        return new SignInResult(SignInStatus.Success, user);
    }
}
