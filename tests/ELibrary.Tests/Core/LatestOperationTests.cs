using ELibrary.Core;

namespace ELibrary.Tests.Core;

/// <summary>Testele Lucrarii 11: o operatie noua o anuleaza pe cea veche.</summary>
public class LatestOperationTests
{
    [Fact]
    public void Start_CancelsThePreviousOperation()
    {
        using var operation = new LatestOperation();
        CancellationToken first = operation.Start();
        CancellationToken second = operation.Start();

        Assert.True(first.IsCancellationRequested);
        Assert.False(second.IsCancellationRequested);
    }

    [Fact]
    public void Cancel_And_Dispose_CancelTheCurrentOperation()
    {
        var operation = new LatestOperation();
        CancellationToken token = operation.Start();
        operation.Cancel();
        Assert.True(token.IsCancellationRequested);

        token = operation.Start();
        operation.Dispose();
        Assert.True(token.IsCancellationRequested);
        operation.Cancel();   // a doua anulare nu mai are ce anula si nu da eroare
    }

    [Fact]
    public async Task AnAwaitedDelay_StopsWhenTheNextOperationStarts()
    {
        using var operation = new LatestOperation();
        Task slow = Task.Delay(TimeSpan.FromSeconds(30), operation.Start());

        operation.Start();   // o cautare noua

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => slow);
    }
}
