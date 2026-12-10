using System.Globalization;
using ELibrary.Core;
using ELibrary.Core.Models;

namespace ELibrary.Tests.Core;

/// <summary>Textele ferestrei de imprumuturi (Lucrarea 7).</summary>
public class LoanTextsTests
{
    private static CurrentLoan Loan(int daysOverdue) =>
        new(1, "Popescu Andrei", "Ion", "BIB-0001", new DateTime(2026, 11, 30), new DateTime(2026, 12, 14), daysOverdue);

    [Fact]
    public void Summary_CountsTheOverdueLoans()
    {
        CurrentLoan[] loans = [Loan(26), Loan(0), Loan(3)];
        Assert.Equal("3 împrumuturi în curs, dintre care 2 restante", LoanTexts.Summary(loans));
    }

    [Fact]
    public void Summary_WithoutOverdueLoans()
    {
        Assert.Equal("1 împrumut în curs", LoanTexts.Summary([Loan(0)]));
        Assert.Equal("Niciun împrumut în curs.", LoanTexts.Summary([]));
    }

    [Fact]
    public void Returned_OnTime()
    {
        Assert.Equal("BIB-0007 a fost returnat la timp.", LoanTexts.Returned("BIB-0007", 0, null));
    }

    [Fact]
    public void Returned_Late_ShowsThePenalty()
    {
        // formatul sumei depinde de cultura: in aplicatie este ro-RO (Lucrarea 5)
        CultureInfo previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ro-RO");
        try
        {
            Assert.Equal("BIB-0030 a fost returnat cu 26 de zile întârziere: penalitate 13,00 lei.",
                LoanTexts.Returned("BIB-0030", 26, 13m));
            Assert.Equal("BIB-0030 a fost returnat cu 1 zi întârziere: penalitate 0,50 lei.",
                LoanTexts.Returned("BIB-0030", 1, 0.5m));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }
}
