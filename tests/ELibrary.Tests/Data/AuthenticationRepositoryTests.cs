using ELibrary.Core.Security;
using ELibrary.Data;

namespace ELibrary.Tests.Data;

/// <summary>
/// Testele Lucrarii 12: autentificarea pe conturile din sql/04_utilizatori.sql
/// (toate cu parola de laborator Biblioteca2026).
/// </summary>
[Collection("Baza")]
public class AuthenticationRepositoryTests
{
    private const string Password = "Biblioteca2026";
    private readonly AuthenticationRepository _authentication = new(TestDatabase.Factory);

    private static int FailedAttempts(string userName) => Convert.ToInt32(TestDatabase.Scalar(
        "SELECT incercari_esuate FROM utilizatori WHERE nume_utilizator = :nume", ("nume", userName)));

    private static void Reset(string userName) => TestDatabase.Execute(
        "UPDATE utilizatori SET incercari_esuate = 0 WHERE nume_utilizator = :nume", ("nume", userName));

    [DbFact]
    public async Task SignIn_TheAdministrator()
    {
        SignInResult result = await _authentication.SignInAsync("  Laura.Avram ", Password);   // spatii, litere mari

        Assert.Equal(SignInStatus.Success, result.Status);
        SignedInUser user = result.User!;
        Assert.Equal("laura.avram", user.UserName);
        Assert.Equal("Avram Laura", user.FullName);
        Assert.Equal(1, user.LibrarianId);
        Assert.Equal(UserRole.Administrator, user.Role);
        Assert.Equal("Bun venit, Avram Laura!", result.Message);
        Assert.NotNull(TestDatabase.Scalar(
            "SELECT ultima_autentificare FROM utilizatori WHERE nume_utilizator = 'laura.avram'"));
    }

    [DbFact]
    public async Task SignIn_ALibrarian()
    {
        SignInResult result = await _authentication.SignInAsync("sorin.toma", Password);

        Assert.Equal(UserRole.Librarian, result.User!.Role);
        Assert.Equal("Toma Sorin", result.User.FullName);
    }

    [DbFact]
    public async Task WrongPassword_UnknownUser_InactiveAccount_GiveTheSameAnswer()
    {
        try
        {
            SignInResult wrongPassword = await _authentication.SignInAsync("sorin.toma", "biblioteca2026");
            SignInResult unknownUser = await _authentication.SignInAsync("ion.popescu", Password);
            SignInResult inactive = await _authentication.SignInAsync("florin.dobre", Password);   // parola corecta

            Assert.All([wrongPassword, unknownUser, inactive], r =>
            {
                Assert.Equal(SignInStatus.WrongCredentials, r.Status);
                Assert.Null(r.User);
                Assert.Equal("Numele de utilizator sau parola nu sunt corecte.", r.Message);
            });
            Assert.Equal(1, FailedAttempts("sorin.toma"));
        }
        finally
        {
            Reset("sorin.toma");
        }
    }

    [DbFact]
    public async Task SuccessfulSignIn_ResetsTheFailedAttempts()
    {
        try
        {
            await _authentication.SignInAsync("carmen.neagu", "gresit");
            await _authentication.SignInAsync("carmen.neagu", "gresit");
            Assert.Equal(2, FailedAttempts("carmen.neagu"));

            await _authentication.SignInAsync("carmen.neagu", Password);
            Assert.Equal(0, FailedAttempts("carmen.neagu"));
        }
        finally
        {
            Reset("carmen.neagu");
        }
    }

    [DbFact]
    public async Task FiveWrongPasswords_LockTheAccount()
    {
        try
        {
            var results = new List<SignInStatus>();
            for (int i = 0; i < AuthenticationRepository.MaxFailedAttempts; i++)
                results.Add((await _authentication.SignInAsync("carmen.neagu", "gresit" + i)).Status);

            Assert.Equal([SignInStatus.WrongCredentials, SignInStatus.WrongCredentials, SignInStatus.WrongCredentials,
                          SignInStatus.WrongCredentials, SignInStatus.Locked], results);

            // contul blocat nu se deschide nici cu parola corecta
            SignInResult correct = await _authentication.SignInAsync("carmen.neagu", Password);
            Assert.Equal(SignInStatus.Locked, correct.Status);
            Assert.StartsWith("Contul este blocat după 5 încercări greșite.", correct.Message);
        }
        finally
        {
            Reset("carmen.neagu");
        }
    }

    [DbFact]
    public void Passwords_AreStoredOnlyAsSaltedHashes()
    {
        // aceeasi parola pentru toate conturile, dar 4 hash-uri diferite (sare diferita)
        Assert.Equal(4, Convert.ToInt32(TestDatabase.Scalar("SELECT COUNT(DISTINCT hash_parola) FROM utilizatori")));
        Assert.Equal(0, Convert.ToInt32(TestDatabase.Scalar(
            "SELECT COUNT(*) FROM utilizatori WHERE hash_parola NOT LIKE 'PBKDF2-SHA256$600000$%' OR hash_parola LIKE '%Biblioteca%'")));
    }
}
