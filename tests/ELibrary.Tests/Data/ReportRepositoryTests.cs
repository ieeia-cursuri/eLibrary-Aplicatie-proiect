using ELibrary.Core;
using ELibrary.Core.Models;
using ELibrary.Data;

namespace ELibrary.Tests.Data;

/// <summary>Testele Lucrarii 10: raportul lunar.</summary>
[Collection("Baza")]
public class ReportRepositoryTests
{
    private readonly ReportRepository _reports = new(TestDatabase.Factory);

    [DbFact]
    public void MonthlyReport_AllMonths_MatchTheLoans()
    {
        var months = _reports.GetMonthlyReport();

        Assert.Equal(188, months.Sum(m => m.Loans));          // toate imprumuturile din baza
        Assert.Equal(months.OrderBy(m => m.Month).Select(m => m.Month), months.Select(m => m.Month));
    }

    [DbFact]
    public void MonthlyReport_PenaltiesIssued_EqualThePenaltiesTable()
    {
        var months = _reports.GetMonthlyReport();
        var cards = new ReaderCardRepository(TestDatabase.Factory);
        decimal fromCards = Enumerable.Range(1, 18).SelectMany(cards.GetPenalties).Sum(p => p.Amount);

        Assert.Equal(fromCards, months.Sum(m => m.PenaltiesIssued));
    }

    [DbFact]
    public void MonthlyReport_Period_IncludesBothEnds()
    {
        var all = _reports.GetMonthlyReport();
        string first = all[0].Month, third = all[2].Month;

        var period = _reports.GetMonthlyReport(first, third);

        Assert.Equal([first, all[1].Month, third], period.Select(m => m.Month));
    }

    [DbFact]
    public void Years_AndPeriodOptions()
    {
        IReadOnlyList<int> years = _reports.GetYears();
        Assert.Equal(years.Order(), years);

        var options = ReportPeriod.Options(DateTime.Today, years);
        var lastYear = _reports.GetMonthlyReport(options[0].FromMonth, options[0].ToMonth);
        Assert.InRange(lastYear.Count, 1, 12);
    }
}
