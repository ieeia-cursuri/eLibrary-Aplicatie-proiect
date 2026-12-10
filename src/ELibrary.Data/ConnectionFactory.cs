using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;

namespace ELibrary.Data;

/// <summary>
/// Creeaza conexiuni deschise la baza bibliotecii. Fiecare operatie isi deschide
/// propria conexiune si o inchide imediat ("using"); ODP.NET pastreaza conexiunile
/// fizice intr-un "pool", deci deschiderea repetata este ieftina.
/// </summary>
public class ConnectionFactory
{
    public ConnectionFactory(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        ConnectionString = connectionString;
    }

    public string ConnectionString { get; }

    /// <summary>Fabrica pentru sirul de conexiune "Biblioteca" din configurare.</summary>
    public static ConnectionFactory FromConfiguration(IConfiguration configuration)
    {
        string? cs = configuration.GetConnectionString(DatabaseConfig.ConnectionName);
        if (string.IsNullOrWhiteSpace(cs))
        {
            throw new InvalidOperationException(
                $"Lipseste sirul de conexiune ConnectionStrings:{DatabaseConfig.ConnectionName} din appsettings.json.");
        }
        return new ConnectionFactory(cs);
    }

    /// <summary>O conexiune noua, deja deschisa. Apelantul o inchide (using).</summary>
    public OracleConnection Open()
    {
        var connection = new OracleConnection(ConnectionString);
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Varianta asincrona a lui Open: firul apelantului nu asteapta conectarea.
    /// Token-ul de anulare opreste o conectare care nu mai este necesara.
    /// </summary>
    public async Task<OracleConnection> OpenAsync(CancellationToken cancellationToken = default)
    {
        var connection = new OracleConnection(ConnectionString);
        try
        {
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    /// <summary>Sirul de conexiune cu parola ascunsa, pentru afisare.</summary>
    public string SafeDescription()
    {
        var builder = new OracleConnectionStringBuilder(ConnectionString);
        if (!string.IsNullOrEmpty(builder.Password)) builder.Password = "*****";
        return builder.ConnectionString;
    }
}
