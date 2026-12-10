namespace ELibrary.Tests;

/// <summary>
/// Caile fisierelor din repository, calculate pornind de la folderul in care
/// ruleaza testele (tests/ELibrary.Tests/bin/...): urcam pana gasim ELibrary.slnx.
/// </summary>
public static class RepoPaths
{
    public static string Root { get; } = FindRoot();

    public static string File(string relativePath) =>
        Path.Combine(Root, relativePath.Replace('/', Path.DirectorySeparatorChar));

    private static string FindRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !System.IO.File.Exists(Path.Combine(dir.FullName, "ELibrary.slnx")))
        {
            dir = dir.Parent;
        }
        return dir?.FullName ?? throw new InvalidOperationException("Nu gasesc ELibrary.slnx.");
    }
}
