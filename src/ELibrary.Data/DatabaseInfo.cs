using System.Diagnostics;
using Oracle.ManagedDataAccess.Client;

namespace ELibrary.Data;

/// <summary>Ce aflam despre conexiune: serverul, contul, numarul de carti.</summary>
public record DatabaseInfo(
    string ServerVersion,
    string User,
    string Service,
    string Host,
    int BookCount,
    TimeSpan ConnectTime)
{
    /// <summary>Deschide o conexiune si citeste informatiile, fara sa blocheze firul apelantului.</summary>
    public static async Task<DatabaseInfo> ReadAsync(ConnectionFactory factory, CancellationToken cancellationToken = default)
    {
        var watch = Stopwatch.StartNew();
        using OracleConnection connection = await factory.OpenAsync(cancellationToken).ConfigureAwait(false);
        watch.Stop();

        using OracleCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT USER, SYS_CONTEXT('USERENV', 'SERVICE_NAME'), SYS_CONTEXT('USERENV', 'SERVER_HOST'), " +
            "       (SELECT COUNT(*) FROM carti) " +
            "FROM   dual";
        using var reader = (OracleDataReader)await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        await reader.ReadAsync(cancellationToken).ConfigureAwait(false);
        return new DatabaseInfo(
            ServerVersion: connection.ServerVersion,
            User: reader.GetString(0),
            Service: reader.GetString(1),
            Host: reader.GetString(2),
            BookCount: reader.GetInt32(3),
            ConnectTime: watch.Elapsed);
    }
}
