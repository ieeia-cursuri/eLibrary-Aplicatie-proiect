using ELibrary.Core;
using ELibrary.Core.Models;

namespace ELibrary.Tests.Core;

/// <summary>Starea imprumuturilor din fisa si explicatia calificativului (Lucrarea 9).</summary>
public class ReaderCardTests
{
    private static readonly DateTime Today = new(2026, 12, 10);

    private static LoanHistoryItem Loan(DateTime due, DateTime? returned) =>
        new(1, "Ion", "BIB-0001", due.AddDays(-14), due, returned);

    [Theory]
    [InlineData("2026-12-14", null, "în curs")]
    [InlineData("2026-12-05", null, "în curs, restant de 5 zile")]
    [InlineData("2026-11-20", "2026-11-20", "returnat")]
    [InlineData("2026-11-20", "2026-11-21", "returnat cu 1 zi întârziere")]
    [InlineData("2026-10-01", "2026-10-31", "returnat cu 30 de zile întârziere")]
    public void LoanStatusText(string due, string? returned, string expected)
    {
        var loan = Loan(DateTime.Parse(due), returned is null ? null : DateTime.Parse(returned));
        Assert.Equal(expected, loan.StatusText(Today));
    }

    [Fact]
    public void ReturnedEarly_IsNotLate()
    {
        Assert.Equal(0, Loan(new DateTime(2026, 11, 20), new DateTime(2026, 11, 10)).DaysLate(Today));
    }

    [Theory]
    [InlineData("FOARTE BUN", false)]
    [InlineData("BUN", false)]
    [InlineData("SATISFĂCĂTOR", true)]
    [InlineData("NESATISFĂCĂTOR", true)]
    [InlineData("FĂRĂ ISTORIC", false)]
    public void Rating_IsExplained(string rating, bool warning)
    {
        Assert.NotEmpty(ReaderRating.Explain(rating));
        Assert.Equal(warning, ReaderRating.IsWarning(rating));
    }

    [Fact]
    public void Penalty_StatusText()
    {
        Assert.Equal("neplătită", new PenaltyItem(2, "Plumb", 9.5m, Today, null).StatusText);
        Assert.Equal("plătită", new PenaltyItem(2, "Plumb", 9.5m, Today, Today).StatusText);
    }
}
