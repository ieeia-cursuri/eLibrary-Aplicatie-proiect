using ELibrary.Core.Models;
using ELibrary.Data;

namespace ELibrary.App;

/// <summary>
/// Formularul modal pentru un imprumut nou: codul exemplarului si cititorul.
/// Pentru cititorul ales aratam raspunsul functiei pkg_biblioteca.poate_imprumuta,
/// dar decizia finala o ia procedura pkg_biblioteca.imprumuta.
/// </summary>
public partial class LendForm : Form
{
    private readonly LoanRepository _loans;
    private readonly ReaderRepository _readers;

    public LendForm(ConnectionFactory database)
    {
        InitializeComponent();
        _loans = new LoanRepository(database);
        _readers = new ReaderRepository(database);
        librarianLabel.Text = "Bibliotecar: " + AppSession.LibrarianName;
    }

    /// <summary>Codul exemplarului imprumutat (dupa OK).</summary>
    public string InventoryCode => codeTextBox.Text.Trim().ToUpperInvariant();

    /// <summary>Numele cititorului (dupa OK).</summary>
    public string ReaderName => (readerComboBox.SelectedItem as ReaderRow)?.FullName ?? "";

    private void LendForm_Load(object sender, EventArgs e)
    {
        try
        {
            // pachetul cauta cititorul dupa e-mail: cititorii fara e-mail nu apar in lista
            readerComboBox.DataSource = _readers.Search(null, includeInactive: true)
                .Where(r => r.Email is not null).ToList();
            readerComboBox.SelectedIndex = -1;
        }
        catch (Exception ex)
        {
            ShowError(AppLog.Failure(this, ex));
        }
    }

    // la alegerea cititorului, intrebam baza daca poate imprumuta
    private void readerComboBox_SelectionChangeCommitted(object sender, EventArgs e)
    {
        if (readerComboBox.SelectedItem is not ReaderRow reader) return;
        try
        {
            string answer = _loans.CanBorrow(reader.Id);
            bool ok = answer == "DA";
            statusLabel.Text = ok ? "Poate împrumuta." : "Nu poate împrumuta: " + answer + ".";
            statusLabel.ForeColor = ok ? Color.ForestGreen : Color.Firebrick;
        }
        catch (Exception ex)
        {
            ShowError(AppLog.Failure(this, ex));
        }
    }

    private void lendButton_Click(object sender, EventArgs e)
    {
        errorLabel.Text = "";
        if (string.IsNullOrWhiteSpace(codeTextBox.Text))
        {
            ShowError("Scrieți codul de inventar al exemplarului (de exemplu BIB-0007).");
            codeTextBox.Focus();
            return;
        }
        if (readerComboBox.SelectedItem is not ReaderRow reader)
        {
            ShowError("Alegeți cititorul.");
            readerComboBox.Focus();
            return;
        }
        try
        {
            _loans.Lend(codeTextBox.Text, reader.Email!, AppSession.LibrarianId);
            AppLog.Info($"Imprumut: exemplarul {codeTextBox.Text.Trim().ToUpperInvariant()}, cititorul {reader.Id}");
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            // regulile sunt in pachet: aratam mesajul lui (ORA-20203, ORA-20204, ORA-20205...)
            ShowError(AppLog.Failure(this, ex));
        }
    }

    private void ShowError(string message) => errorLabel.Text = message;
}
