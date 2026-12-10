using ELibrary.Core.Logging;
using ELibrary.Data;

namespace ELibrary.App;

/// <summary>
/// Jurnalul aplicatiei (Lucrarea 13), in %LOCALAPPDATA%\eLibrary\jurnal: un folder al
/// utilizatorului, in care aplicatia are voie sa scrie oriunde ar fi instalata.
/// Fiecare linie incepe cu utilizatorul autentificat, daca exista.
/// Nu se scriu niciodata parole si nici date personale care nu sunt necesare (se scrie cheia, nu emailul).
/// </summary>
public static class AppLog
{
    public static FileLog Log { get; private set; } = new(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "eLibrary", "jurnal"));

    /// <summary>Alt folder pentru jurnal (setarea Jurnal:Folder din appsettings.json).</summary>
    public static void UseDirectory(string directory) => Log = new FileLog(directory);

    private static string Prefix => AppSession.User is { } user ? user.UserName + ": " : "";

    public static void Info(string message) => Log.Info(Prefix + message);

    public static void Error(string message, Exception exception) => Log.Error(Prefix + message, exception);

    /// <summary>
    /// O eroare tratata intr-o fereastra: o scrie in jurnal si intoarce mesajul pentru utilizator.
    /// Refuzurile regulilor bibliotecii (ORA-20xxx) sunt situatii normale: doar mesajul.
    /// Celelalte (conexiune, constrangeri, erori de program) se scriu cu stiva de apeluri.
    /// </summary>
    public static string Failure(Form form, Exception exception)
    {
        string message = DatabaseErrors.Describe(exception);
        if (DatabaseErrors.IsApplicationError(exception))
            Log.Info($"{Prefix}{form.Name}: refuzat: {message}");
        else
            Log.Warning($"{Prefix}{form.Name}: {message}", exception);
        return message;
    }
}
