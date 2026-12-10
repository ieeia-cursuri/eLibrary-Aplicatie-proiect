using System.Text;
using ELibrary.Core;
using ELibrary.Core.Models;
using ELibrary.Data;

namespace ELibrary.App;

/// <summary>
/// Raportul lunar: tabelul (vederea v_raport_lunar), graficul unei serii alese
/// si salvarea raportului intr-un fisier CSV.
/// </summary>
public partial class ReportsForm : Form
{
    private readonly ReportRepository _reports;
    private IReadOnlyList<MonthlyReport> _months = [];
    private readonly LatestOperation _load = new();   // o perioada noua anuleaza citirea celei vechi

    /// <summary>Seriile care se pot desena: numele si valoarea din fiecare luna.</summary>
    private static readonly (string Name, Func<MonthlyReport, double> Value, string Format)[] Series =
    [
        ("Împrumuturi", m => m.Loans, "N0"),
        ("Cititori diferiți", m => m.Readers, "N0"),
        ("Returnări întârziate", m => m.LateReturns, "N0"),
        ("Penalități emise (lei)", m => (double)m.PenaltiesIssued, "N1"),
        ("Penalități încasate (lei)", m => (double)m.PenaltiesCollected, "N1"),
    ];

    public ReportsForm(ConnectionFactory database)
    {
        InitializeComponent();
        _reports = new ReportRepository(database);
        seriesComboBox.Items.AddRange(Series.Select(s => (object)s.Name).ToArray());
        seriesComboBox.SelectedIndex = 0;
    }

    private async void ReportsForm_Load(object sender, EventArgs e)
    {
        summaryLabel.Text = "Se încarcă...";
        try
        {
            periodComboBox.DataSource = ReportPeriod.Options(DateTime.Today, await _reports.GetYearsAsync(_load.Start()));
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception ex)
        {
            summaryLabel.Text = "Eroare: " + AppLog.Failure(this, ex);
            return;
        }
        await LoadReportAsync();
    }

    private async Task LoadReportAsync()
    {
        if (periodComboBox.SelectedItem is not ReportPeriod period) return;
        CancellationToken token = _load.Start();
        summaryLabel.Text = $"Se încarcă raportul: {period.Name}...";
        exportButton.Enabled = false;   // nu salvam un raport pe jumatate incarcat
        Cursor = Cursors.AppStarting;
        try
        {
            _months = await _reports.GetMonthlyReportAsync(period.FromMonth, period.ToMonth, token);
            token.ThrowIfCancellationRequested();
            reportBindingSource.DataSource = _months;
            summaryLabel.Text = $"{period.Name}: " +
                $"{RomanianText.Count(_months.Sum(m => m.Loans), "împrumut", "împrumuturi")}, " +
                $"{RomanianText.Count(_months.Sum(m => m.LateReturns), "returnare întârziată", "returnări întârziate")}, " +
                $"penalități emise {_months.Sum(m => m.PenaltiesIssued):N2} lei, încasate {_months.Sum(m => m.PenaltiesCollected):N2} lei";
            UpdateChart();
        }
        catch (OperationCanceledException)
        {
            return;   // alta perioada aleasa intre timp, sau fereastra inchisa
        }
        catch (Exception ex)
        {
            summaryLabel.Text = "Eroare: " + AppLog.Failure(this, ex);
        }
        exportButton.Enabled = true;
        Cursor = Cursors.Default;
    }

    // graficul arata seria aleasa, pentru lunile din tabel
    private void UpdateChart()
    {
        var series = Series[Math.Max(0, seriesComboBox.SelectedIndex)];
        chart.Text = $"{series.Name} pe lună";
        chart.ValueFormat = series.Format;
        chart.SetData(MonthlyReport.ChartLabels(_months), _months.Select(series.Value).ToList());
    }

    private async void periodComboBox_SelectionChangeCommitted(object sender, EventArgs e) => await LoadReportAsync();

    private void ReportsForm_FormClosed(object sender, FormClosedEventArgs e) => _load.Dispose();

    private void seriesComboBox_SelectionChangeCommitted(object sender, EventArgs e) => UpdateChart();

    // Salveaza CSV: fisierul se deschide in Excel, cu diacriticele si zecimalele corecte
    private void exportButton_Click(object sender, EventArgs e)
    {
        saveFileDialog.FileName = $"raport-lunar-{DateTime.Today:yyyy-MM-dd}.csv";
        if (saveFileDialog.ShowDialog(this) != DialogResult.OK) return;
        SaveCsv(saveFileDialog.FileName);
    }

    private void SaveCsv(string fileName)
    {
        string csv = CsvWriter.Write(
            ["Luna", "Împrumuturi", "Cititori", "Returnări întârziate", "Penalități emise", "Penalități încasate"],
            _months.Select(m => new object?[] { m.Month, m.Loans, m.Readers, m.LateReturns, m.PenaltiesIssued, m.PenaltiesCollected }),
            AppCulture.Romanian);
        try
        {
            // UTF-8 cu BOM (marcajul de la inceputul fisierului): Excel recunoaste astfel diacriticele
            File.WriteAllText(fileName, csv, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            summaryLabel.Text = $"Raportul a fost salvat în {fileName}.";
            AppLog.Info($"Raport lunar salvat: {fileName}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // IOException: de exemplu, fisierul este deschis in Excel;
            // UnauthorizedAccessException: folder fara drept de scriere (gasita in jurnal, Lucrarea 13)
            MessageBox.Show(this, "Fișierul nu a putut fi salvat: " + AppLog.Failure(this, ex), "Rapoarte",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // lunile cu returnari intarziate au valoarea cu rosu
    private void reportGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (reportGrid.Columns[e.ColumnIndex] == lateColumn && e.Value is int late && late > 0)
            e.CellStyle!.ForeColor = Color.Firebrick;
    }
}
