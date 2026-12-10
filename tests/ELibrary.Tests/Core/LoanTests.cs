using ELibrary.Core.Models;

namespace ELibrary.Tests.Core;

/// <summary>Imprumutul: in curs, intarziere.</summary>
public class LoanTests
{
    private static readonly DateTime Today = new(2026, 12, 10);

    [Fact]
    public void OpenLoan_BeforeDueDate_IsNotOverdue()
    {
        var loan = new Loan { LoanDate = Today.AddDays(-3), DueDate = Today.AddDays(11) };

        Assert.True(loan.IsOpen);
        Assert.Equal(0, loan.DaysOverdue(Today));
        Assert.False(loan.IsOverdue(Today));
    }

    [Fact]
    public void OpenLoan_AfterDueDate_CountsTheDaysUntilToday()
    {
        var loan = new Loan { LoanDate = Today.AddDays(-40), DueDate = Today.AddDays(-26) };

        Assert.Equal(26, loan.DaysOverdue(Today));
        Assert.True(loan.IsOverdue(Today));
    }

    [Fact]
    public void ClosedLoan_CountsTheDaysUntilTheReturn()
    {
        var loan = new Loan
        {
            LoanDate = new DateTime(2026, 3, 1),
            DueDate = new DateTime(2026, 3, 15),
            ReturnDate = new DateTime(2026, 3, 19)
        };

        Assert.False(loan.IsOpen);
        Assert.Equal(4, loan.DaysOverdue(Today));
        Assert.False(loan.IsOverdue(Today));   // incheiat: nu mai este restant
    }

    [Fact]
    public void DaysOverdue_IgnoresTheTimeOfDay()
    {
        var loan = new Loan { LoanDate = Today.AddDays(-15), DueDate = Today.AddDays(-1).AddHours(23) };
        Assert.Equal(1, loan.DaysOverdue(Today.AddHours(8)));
    }
}
