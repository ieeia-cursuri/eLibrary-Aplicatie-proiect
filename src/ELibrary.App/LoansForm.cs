using ELibrary.Core;
using ELibrary.Core.Models;
using ELibrary.Data;

namespace ELibrary.App;

/// <summary>
/// Imprumuturile in curs si operatiile bibliotecarului: imprumuta, returneaza, prelungeste.
/// Toate trec prin pachetul pkg_biblioteca; rezultatul sau motivul refuzului apare jos, in bara de mesaje.
/// </summary>
public partial class LoansForm : Form
{
    private readonly ConnectionFactory _database;
    private readonly LoanRepository _loans;

    public LoansForm(ConnectionFactory database)
    {
        InitializeComponent();
        _database = database;
        _loans = new LoanRepository(database);
    }

    private void LoansForm_Load(object sender, EventArgs e) => LoadLoans();

    private void LoadLoans(string? selectCode = null)
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            IReadOnlyList<CurrentLoan> loans = _loans.GetCurrentLoans(searchTextBox.Text);
            loansBindingSource.DataSource = loans;
            summaryLabel.Text = LoanTexts.Summary(loans);
            if (selectCode is not null)
            {
                int index = loans.ToList().FindIndex(l => l.InventoryCode == selectCode);
                if (index >= 0) loansBindingSource.Position = index;
            }
        }
        catch (Exception ex)
        {
            ShowMessage(AppLog.Failure(this, ex), error: true);
        }
        finally
        {
            Cursor = Cursors.Default;
            UpdateButtons();
        }
    }

    private CurrentLoan? Selected => loansBindingSource.Current as CurrentLoan;

    private void UpdateButtons()
    {
        returnButton.Enabled = extendButton.Enabled = Selected is not null;
    }

    private void loansBindingSource_CurrentChanged(object sender, EventArgs e) => UpdateButtons();

    private void searchTextBox_TextChanged(object sender, EventArgs e)
    {
        searchTimer.Stop();
        searchTimer.Start();
    }

    private void searchTimer_Tick(object sender, EventArgs e)
    {
        searchTimer.Stop();
        LoadLoans();
    }

    private void lendButton_Click(object sender, EventArgs e)
    {
        using var form = new LendForm(_database);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            searchTextBox.Clear();   // ca imprumutul nou sa fie in lista
            LoadLoans(form.InventoryCode);
            ShowMessage($"{form.InventoryCode} a fost împrumutat lui {form.ReaderName}.", error: false);
        }
    }

    private void returnButton_Click(object sender, EventArgs e)
    {
        if (Selected is not CurrentLoan loan) return;
        try
        {
            ReturnResult result = _loans.Return(loan.InventoryCode);
            AppLog.Info($"Returnare: {result.InventoryCode}, {result.DaysLate} zile intarziere, penalitate {result.Penalty:0.00}");
            LoadLoans();
            ShowMessage(LoanTexts.Returned(result.InventoryCode, result.DaysLate, result.Penalty), error: false);
        }
        catch (Exception ex)
        {
            ShowMessage(AppLog.Failure(this, ex), error: true);
        }
    }

    private void extendButton_Click(object sender, EventArgs e)
    {
        if (Selected is not CurrentLoan loan) return;
        try
        {
            DateTime due = _loans.Extend(loan.InventoryCode, 7);
            AppLog.Info($"Prelungire: {loan.InventoryCode}, scadenta {due:yyyy-MM-dd}");
            LoadLoans(loan.InventoryCode);
            ShowMessage($"Scadența pentru {loan.InventoryCode} a fost prelungită până la {due:dd.MM.yyyy}.", error: false);
        }
        catch (Exception ex)
        {
            // de exemplu ORA-20003: cartea este rezervata de alti cititori
            ShowMessage(AppLog.Failure(this, ex), error: true);
        }
    }

    // bara de mesaje: verde pentru reusita, rosu pentru refuz
    private void ShowMessage(string text, bool error)
    {
        messageLabel.Text = text;
        messageLabel.ForeColor = error ? Color.Firebrick : Color.ForestGreen;
    }

    // restantele apar cu rosu
    private void loansGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (loansGrid.Rows[e.RowIndex].DataBoundItem is CurrentLoan { IsOverdue: true })
        {
            e.CellStyle!.ForeColor = Color.Firebrick;
        }
    }
}
