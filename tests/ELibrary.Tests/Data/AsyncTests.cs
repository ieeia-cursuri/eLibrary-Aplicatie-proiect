using System.Diagnostics;
using ELibrary.Data;
using Oracle.ManagedDataAccess.Client;

namespace ELibrary.Tests.Data;

/// <summary>Testele Lucrarii 11: metodele asincrone si anularea lor.</summary>
[Collection("Baza")]
public class AsyncTests
{
    // o interogare care ar dura multe secunde: produsul cartezian al vederii all_objects cu ea insasi
    private const string SlowQuery =
        "SELECT COUNT(*) FROM all_objects a, all_objects b WHERE a.object_id + b.object_id < 0";

    [DbFact]
    public async Task SearchAsync_WithACancelledToken_DoesNotRun()
    {
        var catalog = new CatalogRepository(TestDatabase.Factory);
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => catalog.SearchAsync("ion", null, cancelled.Token));
    }

    [DbFact]
    public async Task ExecuteAsync_ReturnsBeforeTheQueryEnds_AndCanBeCancelled()
    {
        using OracleConnection connection = await TestDatabase.Factory.OpenAsync();
        using OracleCommand command = connection.CreateCommand();
        command.CommandText = SlowQuery;
        using var cancellation = new CancellationTokenSource();
        var watch = Stopwatch.StartNew();

        Task<object?> query = command.ExecuteScalarAsync(cancellation.Token);
        Assert.False(query.IsCompleted);           // apelul s-a intors, interogarea ruleaza pe server

        cancellation.CancelAfter(300);
        var ex = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => query);

        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(5), $"anularea a durat {watch.Elapsed}");
        var oracle = Assert.IsType<OracleException>(ex.InnerException);
        Assert.Equal(1013, oracle.Number);         // ORA-01013: user requested cancel of current operation

        // conexiunea ramane utilizabila dupa anulare
        command.CommandText = "SELECT COUNT(*) FROM carti";
        Assert.Equal(29, Convert.ToInt32(await command.ExecuteScalarAsync()));
    }
}
