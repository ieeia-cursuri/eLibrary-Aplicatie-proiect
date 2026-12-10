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

        // configurarea: appsettings.json (+ appsettings.Local.json, variabilele ELIB_...)
        IConfiguration configuration = DatabaseConfig.Load();
        ConnectionFactory database;
        try
        {
            database = ConnectionFactory.FromConfiguration(configuration);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "eLibrary", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new MainForm(database));
    }
}
