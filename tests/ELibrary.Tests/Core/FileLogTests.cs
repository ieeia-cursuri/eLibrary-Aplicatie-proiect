using ELibrary.Core.Logging;

namespace ELibrary.Tests.Core;

/// <summary>Testele Lucrarii 13: jurnalul aplicatiei, intr-un folder temporar.</summary>
public sealed class FileLogTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "elibrary-teste-" + Guid.NewGuid().ToString("N"));
    private DateTime _now = new(2026, 12, 10, 14, 5, 9, 123);

    private FileLog CreateLog(int keepDays = 30) => new(_directory, keepDays, () => _now);

    public void Dispose()
    {
        if (Directory.Exists(_directory)) Directory.Delete(_directory, recursive: true);
    }

    [Fact]
    public void FormatLine_TimeLevelMessage()
    {
        Assert.Equal("2026-12-10 14:05:09.123 [INF] Pornire eLibrary 1.0.0",
                     FileLog.FormatLine(_now, LogLevel.Information, "Pornire eLibrary 1.0.0"));
        Assert.StartsWith("2026-12-10 14:05:09.123 [AVT] ", FileLog.FormatLine(_now, LogLevel.Warning, "x"));
        Assert.StartsWith("2026-12-10 14:05:09.123 [ERR] ", FileLog.FormatLine(_now, LogLevel.Error, "x"));
    }

    [Fact]
    public void FormatLine_WithException_AddsTypeMessageAndStack()
    {
        Exception error;
        try { throw new InvalidOperationException("ceva nu a mers"); }
        catch (Exception ex) { error = ex; }

        string[] lines = FileLog.FormatLine(_now, LogLevel.Error, "Eroare neprevazuta", error)
                                .Split(Environment.NewLine);

        Assert.Equal("2026-12-10 14:05:09.123 [ERR] Eroare neprevazuta", lines[0]);
        Assert.Equal("System.InvalidOperationException: ceva nu a mers", lines[1]);
        Assert.Contains(nameof(FormatLine_WithException_AddsTypeMessageAndStack), lines[2]);   // stiva de apeluri
    }

    [Fact]
    public void Write_AppendsToTheFileOfTheDay()
    {
        FileLog log = CreateLog();
        log.Info("prima");
        log.Warning("a doua");
        _now = _now.AddDays(1);
        log.Info("a treia, a doua zi");

        string day1 = Path.Combine(_directory, "elibrary-2026-12-10.log");
        Assert.Equal(["2026-12-10 14:05:09.123 [INF] prima", "2026-12-10 14:05:09.123 [AVT] a doua"], File.ReadAllLines(day1));
        Assert.Equal(Path.Combine(_directory, "elibrary-2026-12-11.log"), log.CurrentFile);
        Assert.Single(File.ReadAllLines(log.CurrentFile));
    }

    [Fact]
    public void Write_FromManyThreads_KeepsEveryLineWhole()
    {
        FileLog log = CreateLog();
        Parallel.For(0, 200, i => log.Info($"linia {i:000} " + new string('x', 100)));

        string[] lines = File.ReadAllLines(log.CurrentFile);
        Assert.Equal(200, lines.Length);
        Assert.All(lines, l => Assert.Matches(@"^2026-12-10 14:05:09\.123 \[INF\] linia \d{3} x{100}$", l));
        Assert.Equal(200, lines.Select(l => l[36..39]).Distinct().Count());
    }

    [Fact]
    public void Write_KeepsDiacritics_WithoutBom()
    {
        FileLog log = CreateLog();
        log.Info("Împrumut: Pădurea spânzuraților");

        byte[] bytes = File.ReadAllBytes(log.CurrentFile);
        Assert.NotEqual(0xEF, bytes[0]);   // fara BOM: fisierul se poate concatena si citi cu orice unealta
        Assert.EndsWith("Împrumut: Pădurea spânzuraților", File.ReadAllLines(log.CurrentFile)[0]);
    }

    [Fact]
    public void Write_WhenTheFolderCannotBeCreated_DoesNotThrow()
    {
        // un fisier obisnuit in locul folderului: CreateDirectory esueaza
        Directory.CreateDirectory(_directory);
        string blocked = Path.Combine(_directory, "nu-este-folder");
        File.WriteAllText(blocked, "");
        var log = new FileLog(blocked, now: () => _now);

        log.Error("nu se poate scrie", new Exception("test"));   // nicio exceptie

        Assert.False(Directory.Exists(blocked));
    }

    [Fact]
    public void DeleteOldFiles_KeepsTheLastDays()
    {
        Directory.CreateDirectory(_directory);
        foreach (string day in new[] { "2026-11-09", "2026-11-10", "2026-12-01", "2026-12-10" })
            File.WriteAllText(Path.Combine(_directory, $"elibrary-{day}.log"), "");
        File.WriteAllText(Path.Combine(_directory, "altceva.log"), "");          // nu este al jurnalului
        File.WriteAllText(Path.Combine(_directory, "elibrary-gresit.log"), "");  // nume fara data

        int deleted = CreateLog(keepDays: 30).DeleteOldFiles();

        Assert.Equal(1, deleted);   // doar 2026-11-09: mai vechi de 30 de zile fata de 2026-12-10
        Assert.Equal(["altceva.log", "elibrary-2026-11-10.log", "elibrary-2026-12-01.log", "elibrary-2026-12-10.log", "elibrary-gresit.log"],
                     Directory.GetFiles(_directory).Select(Path.GetFileName).Order());
    }
}
