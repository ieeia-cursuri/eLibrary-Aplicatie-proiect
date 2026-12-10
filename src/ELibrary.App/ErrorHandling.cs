namespace ELibrary.App;

/// <summary>
/// Plasa de siguranta a aplicatiei (Lucrarea 13): o exceptie pe care nicio fereastra
/// nu a prins-o nu mai inchide brusc aplicatia, ci ajunge aici, se scrie in jurnal si
/// se arata intr-o fereastra de eroare.
/// </summary>
public static class ErrorHandling
{
    /// <summary>Se apeleaza in Main, inainte de crearea primei ferestre.</summary>
    public static void Install()
    {
        // exceptiile din handlerele ferestrelor (inclusiv din async void) ajung la ThreadException
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ShowUnexpected(e.Exception);

        // exceptiile de pe alte fire: aplicatia se inchide oricum, dar lasa o urma in jurnal
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            AppLog.Error("Eroare fatala, aplicatia se inchide",
                         e.ExceptionObject as Exception ?? new Exception(e.ExceptionObject?.ToString()));

        // un Task care a esuat si pe care nu l-a asteptat nimeni (un await uitat)
        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            AppLog.Error("Eroare intr-un Task neasteptat", e.Exception);
            e.SetObserved();
        };
    }

    /// <summary>Scrie eroarea in jurnal si pregateste fereastra care o arata.</summary>
    public static ErrorForm CreateForm(Exception exception)
    {
        AppLog.Error("Eroare neprevazuta", exception);
        return new ErrorForm(exception, AppLog.Log.CurrentFile);
    }

    private static void ShowUnexpected(Exception exception)
    {
        using ErrorForm form = CreateForm(exception);
        if (form.ShowDialog() == DialogResult.Abort) Application.Exit();
    }
}
