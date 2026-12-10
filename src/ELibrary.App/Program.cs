using ELibrary.Data;
using Microsoft.Extensions.Configuration;

namespace ELibrary.App;

static class Program
{
    /// <summary>
    /// Punctul de intrare al aplicatiei.
    /// </summary>
    [STAThread]   // Windows Forms cere un fir de executie "single-threaded apartment"
    static void Main()
    {
        // setarile implicite ale aplicatiei: stiluri vizuale, scalarea pentru ecrane cu DPI mare,
        // fontul implicit (vezi https://aka.ms/applicationconfiguration)
        ApplicationConfiguration.Initialize();

        // plasa de siguranta: erorile neprinse ajung in jurnal si intr-o fereastra (Lucrarea 13)
        ErrorHandling.Install();

        // formatele romanesti pentru numere si date (79,70 lei), indiferent de setarile Windows
        AppCulture.Apply();

        // configurarea: appsettings.json (+ appsettings.Local.json, variabilele ELIB_...)
        IConfiguration configuration = DatabaseConfig.Load();

        // jurnalul: implicit in %LOCALAPPDATA%\eLibrary\jurnal; alt folder cu Jurnal:Folder
        string? logFolder = configuration["Jurnal:Folder"];
        if (!string.IsNullOrWhiteSpace(logFolder)) AppLog.UseDirectory(Environment.ExpandEnvironmentVariables(logFolder));
        AppLog.Info($"Pornire eLibrary {Application.ProductVersion.Split('+')[0]} " +
                    $"(.NET {Environment.Version}, Windows {Environment.OSVersion.Version})");
        AppLog.Log.DeleteOldFiles();
        ConnectionFactory database;
        try
        {
            database = ConnectionFactory.FromConfiguration(configuration);
        }
        catch (InvalidOperationException ex)
        {
            AppLog.Error("Configurare invalida", ex);
            MessageBox.Show(ex.Message, "eLibrary", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        AppLog.Info("Baza de date: " + database.SafeDescription());   // fara parola

        // autentificarea: fereastra modala, inaintea ferestrei principale (Lucrarea 12)
        using (var login = new LoginForm(database))
        {
            if (login.ShowDialog() != DialogResult.OK || login.User is null) return;
            AppSession.SignIn(login.User);
        }

        Application.Run(new MainForm(database));
        AppLog.Info("Inchidere eLibrary");
    }
}
