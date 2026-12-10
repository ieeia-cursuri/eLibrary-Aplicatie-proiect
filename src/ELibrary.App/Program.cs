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
        Application.Run(new MainForm());
    }
}
