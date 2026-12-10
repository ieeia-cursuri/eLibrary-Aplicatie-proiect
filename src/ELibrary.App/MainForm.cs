using ELibrary.Core.Security;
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

        // utilizatorul autentificat si ce are voie sa vada (Lucrarea 12)
        if (AppSession.User is SignedInUser user) userLabel.Text = $"{user.FullName} ({user.Role.DisplayName()})";
        reportsMenu.Visible = AppSession.Can(Permission.ViewReports);
    }

    // dupa afisarea ferestrei verificam conexiunea si o aratam in bara de stare
    // (asincron: meniul se poate folosi cat timp se deschide prima conexiune)
    private async void MainForm_Shown(object sender, EventArgs e)
    {
        await CheckConnectionAsync();
    }

    private async Task CheckConnectionAsync()
    {
        statusLabel.Text = "Conectare la baza de date...";
        statusLabel.ForeColor = SystemColors.ControlText;
        Cursor = Cursors.AppStarting;
        try
        {
            DatabaseInfo info = await DatabaseInfo.ReadAsync(_database);
            statusLabel.Text = $"Conectat: {info.User}@{info.Service} · Oracle {info.ServerVersion} · {info.BookCount} cărți în catalog";
        }
        catch (Exception ex)
        {
            statusLabel.Text = "Neconectat: " + AppLog.Failure(this, ex);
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

    // Catalog > Cauta carti: fereastra nemodala, deschisa o singura data
    private void searchCatalogMenuItem_Click(object sender, EventArgs e)
    {
        ShowSingle(() => new CatalogForm(_database));
    }

    // Cititori > Lista cititorilor
    private void readersListMenuItem_Click(object sender, EventArgs e)
    {
        ShowSingle(() => new ReadersForm(_database));
    }

    // Imprumuturi > Imprumuturi in curs
    private void currentLoansMenuItem_Click(object sender, EventArgs e)
    {
        ShowSingle(() => new LoansForm(_database));
    }

    // Rapoarte > Activitatea lunara
    private void monthlyReportMenuItem_Click(object sender, EventArgs e)
    {
        ShowSingle(() => new ReportsForm(_database));
    }

    /// <summary>
    /// Deschide o fereastra nemodala de tipul T. Daca exista deja una deschisa,
    /// o aduce in fata in loc sa creeze a doua.
    /// </summary>
    private void ShowSingle<T>(Func<T> create) where T : Form
    {
        T? open = Application.OpenForms.OfType<T>().FirstOrDefault();
        if (open is not null)
        {
            if (open.WindowState == FormWindowState.Minimized) open.WindowState = FormWindowState.Normal;
            open.Activate();
            return;
        }
        T form = create();
        form.Show(this);   // Show, nu ShowDialog: putem lucra in paralel si in fereastra principala
    }

    // Ajutor > Despre conexiune
    private void connectionMenuItem_Click(object sender, EventArgs e)
    {
        using var form = new ConnectionInfoForm(_database);
        form.ShowDialog(this);
    }

    // Ajutor > Jurnalul aplicatiei: folderul cu fisierele jurnalului, in Explorer
    private void logMenuItem_Click(object sender, EventArgs e)
    {
        Directory.CreateDirectory(AppLog.Log.Directory);
        System.Diagnostics.Process.Start("explorer.exe", AppLog.Log.Directory);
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
