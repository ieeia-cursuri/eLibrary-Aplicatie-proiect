using ELibrary.Data;

namespace ELibrary.App;

/// <summary>
/// Fereastra principala: meniul aplicatiei si bara de stare.
/// Partea vizuala (controalele si proprietatile lor) este in MainForm.Designer.cs.
/// </summary>
public partial class MainForm : Form
{
    private readonly ConnectionFactory _database;

    public MainForm(ConnectionFactory database)
    {
        InitializeComponent();
        _database = database;
        versionLabel.Text = "versiunea " + Application.ProductVersion.Split('+')[0];
    }

    // dupa afisarea ferestrei verificam conexiunea si o aratam in bara de stare
    private void MainForm_Shown(object sender, EventArgs e)
    {
        CheckConnection();
    }

    private void CheckConnection()
    {
        statusLabel.Text = "Conectare la baza de date...";
        statusLabel.ForeColor = SystemColors.ControlText;
        Cursor = Cursors.WaitCursor;
        Refresh();   // redeseneaza acum, inainte de operatia care blocheaza fereastra
        try
        {
            DatabaseInfo info = DatabaseInfo.Read(_database);
            statusLabel.Text = $"Conectat: {info.User}@{info.Service} · Oracle {info.ServerVersion} · {info.BookCount} cărți în catalog";
        }
        catch (Exception ex)
        {
            statusLabel.Text = "Neconectat: " + DatabaseErrors.Describe(ex);
            statusLabel.ForeColor = Color.Firebrick;
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    // Fisier > Iesire: inchide fereastra principala, deci si aplicatia
    private void exitMenuItem_Click(object sender, EventArgs e)
    {
        Close();
    }

    // Ajutor > Despre conexiune
    private void connectionMenuItem_Click(object sender, EventArgs e)
    {
        using var form = new ConnectionInfoForm(_database);
        form.ShowDialog(this);
    }

    // Ajutor > Despre eLibrary
    private void aboutMenuItem_Click(object sender, EventArgs e)
    {
        MessageBox.Show(this,
            "eLibrary – aplicația desktop a bibliotecii universitare\n" +
            "C# 14, .NET 10, Windows Forms, Oracle Database 21c XE\n\n" +
            "github.com/ieeia-cursuri/eLibrary-Aplicatie-proiect",
            "Despre eLibrary", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // inainte de inchidere, cerem confirmarea utilizatorului
    private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing &&
            MessageBox.Show(this, "Închideți aplicația?", "eLibrary",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
        {
            e.Cancel = true;   // anuleaza inchiderea
        }
    }
}
