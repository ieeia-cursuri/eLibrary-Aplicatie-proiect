using ELibrary.Data;

namespace ELibrary.App;

/// <summary>
/// Ajutor > Despre conexiune: sirul de conexiune (fara parola), serverul,
/// contul conectat si numarul de carti, citite la deschiderea ferestrei.
/// </summary>
public partial class ConnectionInfoForm : Form
{
    private readonly ConnectionFactory _database;

    public ConnectionInfoForm(ConnectionFactory database)
    {
        InitializeComponent();
        _database = database;
    }

    private async void ConnectionInfoForm_Load(object sender, EventArgs e)
    {
        await ShowInfoAsync();
    }

    private async void retryButton_Click(object sender, EventArgs e)
    {
        await ShowInfoAsync();
    }

    private async Task ShowInfoAsync()
    {
        infoListView.Items.Clear();
        AddRow("Șirul de conexiune", _database.SafeDescription());
        Cursor = Cursors.WaitCursor;
        retryButton.Enabled = false;   // un singur test de conexiune odata
        try
        {
            DatabaseInfo info = await DatabaseInfo.ReadAsync(_database);
            AddRow("Serverul Oracle", info.ServerVersion);
            AddRow("Gazda serverului", info.Host);
            AddRow("Serviciul", info.Service);
            AddRow("Utilizatorul", info.User);
            AddRow("Cărți în catalog", info.BookCount.ToString());
            AddRow("Timpul de conectare", $"{info.ConnectTime.TotalMilliseconds:F0} ms");
        }
        catch (Exception ex)
        {
            AddRow("Eroare", DatabaseErrors.Describe(ex)).ForeColor = Color.Firebrick;
        }
        finally
        {
            Cursor = Cursors.Default;
            retryButton.Enabled = true;
        }
    }

    private ListViewItem AddRow(string name, string value) =>
        infoListView.Items.Add(new ListViewItem([name, value]));
}
