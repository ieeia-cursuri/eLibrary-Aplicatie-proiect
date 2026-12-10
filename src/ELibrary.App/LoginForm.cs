using ELibrary.Core.Security;
using ELibrary.Data;

namespace ELibrary.App;

/// <summary>
/// Autentificarea: fereastra modala afisata inaintea ferestrei principale. Dupa OK,
/// proprietatea User contine utilizatorul autentificat.
/// </summary>
public partial class LoginForm : Form
{
    private readonly AuthenticationRepository _authentication;
    private bool _busy;   // verificarea in curs: fereastra nu se inchide

    public LoginForm(ConnectionFactory database)
    {
        InitializeComponent();
        _authentication = new AuthenticationRepository(database);
    }

    /// <summary>Utilizatorul autentificat (dupa DialogResult.OK).</summary>
    public SignedInUser? User { get; private set; }

    private async void signInButton_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(userNameTextBox.Text) || passwordTextBox.TextLength == 0)
        {
            ShowError("Scrieți numele de utilizator și parola.");
            return;
        }

        SetBusy(true);
        messageLabel.ForeColor = SystemColors.ControlText;
        messageLabel.Text = "Se verifică...";
        try
        {
            SignInResult result = await _authentication.SignInAsync(userNameTextBox.Text, passwordTextBox.Text);
            if (result.Status == SignInStatus.Success)
            {
                AppLog.Info($"Autentificare reusita: {result.User!.UserName} ({result.User.Role.DisplayName()})");
                User = result.User;
                _busy = false;
                DialogResult = DialogResult.OK;   // inchide fereastra modala
                return;
            }
            // numele scris, niciodata parola
            AppLog.Log.Warning($"Autentificare esuata: '{userNameTextBox.Text.Trim()}' ({result.Status})");
            ShowError(result.Message);
        }
        catch (Exception ex)
        {
            ShowError(AppLog.Failure(this, ex));
        }
        SetBusy(false);
        // parola gresita se scrie din nou: o stergem si mutam cursorul in ea
        passwordTextBox.Clear();
        passwordTextBox.Focus();
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        userNameTextBox.Enabled = passwordTextBox.Enabled = signInButton.Enabled = cancelButton.Enabled = !busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
    }

    private void ShowError(string message)
    {
        messageLabel.ForeColor = Color.Firebrick;
        messageLabel.Text = message;
    }

    // cat timp se verifica parola, fereastra nu se poate inchide (nici cu X, nici cu Alt+F4)
    private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_busy) e.Cancel = true;
    }

    // Caps Lock activat este cauza frecventa a unei parole "gresite"
    private void passwordTextBox_KeyUp(object sender, KeyEventArgs e) => UpdateCapsLock();

    private void passwordTextBox_Enter(object sender, EventArgs e) => UpdateCapsLock();

    private void UpdateCapsLock() => capsLockLabel.Visible = IsKeyLocked(Keys.CapsLock);
}
