using System.Globalization;
using ELibrary.Core;
using ELibrary.Core.Models;

namespace ELibrary.Tests.Core;

/// <summary>Scara graficului, exportul CSV si perioadele raportului (Lucrarea 10).</summary>
public class ReportTests
{
    private static readonly CultureInfo Romanian = CultureInfo.GetCultureInfo("ro-RO");

    [Theory]
    [InlineData(15, 15, 5)]
    [InlineData(22.5, 25, 5)]
    [InlineData(8, 8, 2)]
    [InlineData(101, 150, 50)]
    [InlineData(0, 1, 1)]
    public void ChartScale_UsesRoundSteps(double max, double expectedMax, double expectedStep)
    {
        Assert.Equal((expectedMax, expectedStep), ChartScale.Nice(max));
    }

    [Theory]
    [InlineData("Ion", "Ion")]
    [InlineData("Ion; Baltagul", "\"Ion; Baltagul\"")]
    [InlineData("Cartea \"Ion\"", "\"Cartea \"\"Ion\"\"\"")]
    [InlineData("două\nrânduri", "\"două\nrânduri\"")]
    public void Csv_Escape(string value, string expected)
    {
        Assert.Equal(expected, CsvWriter.Escape(value));
    }

    [Fact]
    public void Csv_Write_UsesTheCultureForNumbers()
    {
        string csv = CsvWriter.Write(["Luna", "Împrumuturi", "Penalități"],
            [["2026-07", 9, 22.5m], ["2026-08", 8, null]], Romanian);

        Assert.Equal("Luna;Împrumuturi;Penalități\r\n2026-07;9;22,50\r\n2026-08;8;\r\n", csv);
    }

    [Fact]
    public void MonthlyReport_NamesAndChartLabels()
    {
        MonthlyReport[] months =
        [
            new("2025-12", 2, 2, 2, 8m, 8m),
            new("2026-01", 10, 7, 1, 1.5m, 4.5m),
            new("2026-02", 14, 7, 1, 1m, 2.5m),
        ];

        Assert.Equal("decembrie 2025", months[0].MonthName);
        Assert.Equal(["dec.\n2025", "ian.\n2026", "feb."], MonthlyReport.ChartLabels(months));
    }

    [Fact]
    public void ReportPeriod_Options()
    {
        var options = ReportPeriod.Options(new DateTime(2026, 12, 10), [2025, 2026]);

        Assert.Equal(["Ultimele 12 luni", "Anul 2026", "Anul 2025", "Tot istoricul"], options.Select(o => o.Name));
        Assert.Equal(("2026-01", "2026-12"), (options[0].FromMonth, options[0].ToMonth));
        Assert.Null(options[3].FromMonth);
    }
}
