namespace ELibrary.App;

/// <summary>
/// Fereastra principala: meniul aplicatiei si bara de stare.
/// Partea vizuala (controalele si proprietatile lor) este in MainForm.Designer.cs.
/// </summary>
public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        versionLabel.Text = "versiunea " + Application.ProductVersion.Split('+')[0];
    }

    // Fisier > Iesire: inchide fereastra principala, deci si aplicatia
    private void exitMenuItem_Click(object sender, EventArgs e)
    {
        Close();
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
