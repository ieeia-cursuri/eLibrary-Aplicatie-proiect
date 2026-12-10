using System.Diagnostics;

namespace ELibrary.App;

/// <summary>
/// Fereastra unei erori neprevazute: un mesaj pe intelesul utilizatorului, locul jurnalului
/// si detaliile tehnice (pentru cine repara aplicatia). Utilizatorul alege daca lucreaza
/// mai departe sau inchide aplicatia.
/// </summary>
public partial class ErrorForm : Form
{
    private readonly string _logFile;

    public ErrorForm(Exception exception, string logFile)
    {
        InitializeComponent();
        _logFile = logFile;
        iconPictureBox.Image = SystemIcons.Error.ToBitmap();
        messageLabel.Text = exception.Message;
        logLinkLabel.Text = "Detaliile au fost scrise în jurnal: " + logFile;
        logLinkLabel.LinkArea = new LinkArea(logLinkLabel.Text.Length - logFile.Length, logFile.Length);
        detailsTextBox.Text = exception.ToString();   // tipul, mesajul si stiva de apeluri
    }

    // deschide folderul jurnalului in Explorer, cu fisierul selectat
    private void logLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        Process.Start("explorer.exe", $"/select,\"{_logFile}\"");
    }
}
