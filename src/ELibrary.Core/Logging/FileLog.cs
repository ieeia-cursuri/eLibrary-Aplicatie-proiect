using System.Globalization;
using System.Text;

namespace ELibrary.Core.Logging;

public enum LogLevel
{
    Information,
    Warning,
    Error
}

/// <summary>
/// Jurnalul aplicatiei: cate un fisier text pe zi (elibrary-2026-12-10.log), cu o linie
/// pentru fiecare eveniment. Jurnalul nu opreste niciodata aplicatia: daca nu se poate
/// scrie (disc plin, drepturi), linia se pierde, dar aplicatia merge mai departe.
/// </summary>
public sealed class FileLog
{
    private readonly object _lock = new();   // un singur fir scrie in fisier la un moment dat
    private readonly Func<DateTime> _now;

    public FileLog(string directory, int keepDays = 30, Func<DateTime>? now = null)
    {
        Directory = directory;
        KeepDays = keepDays;
        _now = now ?? (() => DateTime.Now);
    }

    public string Directory { get; }

    /// <summary>Cate zile se pastreaza fisierele vechi.</summary>
    public int KeepDays { get; }

    /// <summary>Fisierul zilei curente.</summary>
    public string CurrentFile => FileFor(_now());

    public string FileFor(DateTime day) =>
        Path.Combine(Directory, $"elibrary-{day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}.log");

    public void Info(string message) => Write(LogLevel.Information, message);

    public void Warning(string message, Exception? exception = null) => Write(LogLevel.Warning, message, exception);

    public void Error(string message, Exception? exception = null) => Write(LogLevel.Error, message, exception);

    /// <summary>O linie a jurnalului: momentul, nivelul, mesajul; dedesubt, eventual, exceptia completa.</summary>
    public static string FormatLine(DateTime time, LogLevel level, string message, Exception? exception = null)
    {
        string code = level switch { LogLevel.Information => "INF", LogLevel.Warning => "AVT", _ => "ERR" };
        string line = $"{time.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)} [{code}] {message}";
        // exceptia cu tipul, mesajul si stiva de apeluri (ToString), pe randurile urmatoare
        return exception is null ? line : line + Environment.NewLine + exception;
    }

    public void Write(LogLevel level, string message, Exception? exception = null)
    {
        DateTime now = _now();
        string text = FormatLine(now, level, message, exception) + Environment.NewLine;
        try
        {
            lock (_lock)
            {
                System.IO.Directory.CreateDirectory(Directory);
                // FileShare.ReadWrite: fisierul se poate citi (si scrie de alta instanta a aplicatiei) in acelasi timp
                using var stream = new FileStream(FileFor(now), FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
                byte[] bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(text);
                stream.Write(bytes);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // jurnalul nu are voie sa opreasca aplicatia
        }
    }

    /// <summary>Sterge fisierele mai vechi de KeepDays zile; intoarce cate a sters.</summary>
    public int DeleteOldFiles()
    {
        if (!System.IO.Directory.Exists(Directory)) return 0;
        DateTime limit = _now().Date.AddDays(-KeepDays);
        int deleted = 0;
        foreach (string file in System.IO.Directory.GetFiles(Directory, "elibrary-*.log"))
        {
            string date = Path.GetFileNameWithoutExtension(file)["elibrary-".Length..];
            if (DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime day)
                && day < limit)
            {
                try
                {
                    File.Delete(file);
                    deleted++;
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                }
            }
        }
        return deleted;
    }
}
