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

    private void ReportsForm_Load(object sender, EventArgs e)
    {
        try
        {
            periodComboBox.DataSource = ReportPeriod.Options(DateTime.Today, _reports.GetYears());
            LoadReport();
        }
        catch (Exception ex)
        {
            summaryLabel.Text = "Eroare: " + DatabaseErrors.Describe(ex);
        }
    }

    private void LoadReport()
    {
        if (periodComboBox.SelectedItem is not ReportPeriod period) return;
        Cursor = Cursors.WaitCursor;
        try
        {
            _months = _reports.GetMonthlyReport(period.FromMonth, period.ToMonth);
            reportBindingSource.DataSource = _months;
            summaryLabel.Text = $"{period.Name}: " +
                $"{RomanianText.Count(_months.Sum(m => m.Loans), "împrumut", "împrumuturi")}, " +
                $"{RomanianText.Count(_months.Sum(m => m.LateReturns), "returnare întârziată", "returnări întârziate")}, " +
                $"penalități emise {_months.Sum(m => m.PenaltiesIssued):N2} lei, încasate {_months.Sum(m => m.PenaltiesCollected):N2} lei";
            UpdateChart();
        }
        catch (Exception ex)
        {
            summaryLabel.Text = "Eroare: " + DatabaseErrors.Describe(ex);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    // graficul arata seria aleasa, pentru lunile din tabel
    private void UpdateChart()
    {
        var series = Series[Math.Max(0, seriesComboBox.SelectedIndex)];
        chart.Text = $"{series.Name} pe lună";
        chart.ValueFormat = series.Format;
        chart.SetData(MonthlyReport.ChartLabels(_months), _months.Select(series.Value).ToList());
    }

    private void periodComboBox_SelectionChangeCommitted(object sender, EventArgs e) => LoadReport();

    private void seriesComboBox_SelectionChangeCommitted(object sender, EventArgs e) => UpdateChart();

    // Salveaza CSV: fisierul se deschide in Excel, cu diacriticele si zecimalele corecte
    private void exportButton_Click(object sender, EventArgs e)
    {
        saveFileDialog.FileName = $"raport-lunar-{DateTime.Today:yyyy-MM-dd}.csv";
        if (saveFileDialog.ShowDialog(this) != DialogResult.OK) return;

        string csv = CsvWriter.Write(
            ["Luna", "Împrumuturi", "Cititori", "Returnări întârziate", "Penalități emise", "Penalități încasate"],
            _months.Select(m => new object?[] { m.Month, m.Loans, m.Readers, m.LateReturns, m.PenaltiesIssued, m.PenaltiesCollected }),
            AppCulture.Romanian);
        try
        {
            // UTF-8 cu BOM (marcajul de la inceputul fisierului): Excel recunoaste astfel diacriticele
            File.WriteAllText(saveFileDialog.FileName, csv, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            summaryLabel.Text = $"Raportul a fost salvat în {saveFileDialog.FileName}.";
        }
        catch (IOException ex)
        {
            // de exemplu, fisierul este deschis in Excel
            MessageBox.Show(this, "Fișierul nu a putut fi salvat: " + ex.Message, "Rapoarte",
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
