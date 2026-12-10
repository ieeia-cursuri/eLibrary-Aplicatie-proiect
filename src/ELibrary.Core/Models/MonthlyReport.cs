using System.Globalization;

namespace ELibrary.Core.Models;

/// <summary>O linie din raportul lunar (vederea v_raport_lunar).</summary>
public record MonthlyReport(
    string Month,                 // "2026-12": se ordoneaza corect si ca text
    int Loans,
    int Readers,
    int LateReturns,
    decimal PenaltiesIssued,
    decimal PenaltiesCollected)
{
    private static readonly CultureInfo Romanian = CultureInfo.GetCultureInfo("ro-RO");

    /// <summary>Prima zi a lunii.</summary>
    public DateTime Start => DateTime.ParseExact(Month, "yyyy-MM", CultureInfo.InvariantCulture);

    /// <summary>"decembrie 2026".</summary>
    public string MonthName => Start.ToString("MMMM yyyy", Romanian);

    /// <summary>
    /// Etichetele axei orizontale a graficului: luna prescurtata, iar sub prima luna
    /// si sub fiecare ianuarie, anul ("ian.\n2026").
    /// </summary>
    public static IReadOnlyList<string> ChartLabels(IReadOnlyList<MonthlyReport> months) =>
        months.Select((m, i) =>
        {
            string label = m.Start.ToString("MMM", Romanian);
            return i == 0 || m.Start.Month == 1 ? $"{label}\n{m.Start.Year}" : label;
        }).ToList();
}

/// <summary>Perioada raportului: un interval de luni, inclusiv capetele ("2026-01" ... "2026-12").</summary>
public record ReportPeriod(string Name, string? FromMonth, string? ToMonth)
{
    public override string ToString() => Name;

    /// <summary>Optiunile listei: ultimele 12 luni, fiecare an cu date, tot istoricul.</summary>
    public static IReadOnlyList<ReportPeriod> Options(DateTime today, IEnumerable<int> years)
    {
        var options = new List<ReportPeriod>
        {
            new("Ultimele 12 luni", today.AddMonths(-11).ToString("yyyy-MM", CultureInfo.InvariantCulture),
                                    today.ToString("yyyy-MM", CultureInfo.InvariantCulture))
        };
        options.AddRange(years.OrderDescending().Select(y => new ReportPeriod($"Anul {y}", $"{y}-01", $"{y}-12")));
        options.Add(new ReportPeriod("Tot istoricul", null, null));
        return options;
    }
}
