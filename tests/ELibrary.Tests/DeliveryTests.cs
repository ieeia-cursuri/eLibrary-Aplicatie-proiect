using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace ELibrary.Tests;

/// <summary>
/// Testele Lucrarii 14: proiectul se poate preda. Istoricul descrie versiunea curenta,
/// scriptul de livrare ruleaza testele si impacheteaza doar fisierele necesare,
/// iar documentatia (lectiile si manualul) are toate figurile si capitolele.
/// </summary>
public class DeliveryTests
{
    private static string Read(string path) => System.IO.File.ReadAllText(RepoPaths.File(path));

    private static string CurrentVersion() =>
        XDocument.Load(RepoPaths.File("Directory.Build.props")).Descendants("Version").Single().Value;

    [Fact]
    public void Changelog_StartsWithTheCurrentVersion()
    {
        string changelog = Read("CHANGELOG.md");
        Match first = Regex.Match(changelog, @"^## \[(?<version>[^\]]+)\] - (?<date>\d{4}-\d{2}-\d{2})$", RegexOptions.Multiline);

        Assert.True(first.Success, "CHANGELOG.md nu are nicio versiune (## [x.y.z] - aaaa-ll-zz).");
        Assert.Equal(CurrentVersion(), first.Groups["version"].Value);
    }

    [Fact]
    public void DeliveryScript_TestsPublishesAndPackages()
    {
        string script = Read("scripts/livrare.ps1");

        Assert.Contains("tests/ruleaza.ps1", script);
        Assert.Contains("-p:PublishProfile=win-x64", script);
        Assert.Contains("Compress-Archive", script);
        Assert.Contains("CHANGELOG.md", script);
    }

    [Fact]
    public void DeliveryScript_CopiesOnlyTheFilesToDeliver()
    {
        // appsettings.Local.json (parolele proprii) nu trebuie sa ajunga in pachet
        string copy = Read("scripts/livrare.ps1").Split('\n').Single(l => l.TrimStart().StartsWith("Copy-Item"));

        Assert.Contains("ELibrary.App.exe", copy);
        Assert.Contains("appsettings.json", copy);
        Assert.Contains("scripts/livrare/CITESTE.txt", copy);
        Assert.DoesNotContain("*", copy);
        Assert.DoesNotContain("appsettings.Local.json", copy);
    }

    [Fact]
    public void Package_HasInstallationNotes()
    {
        string notes = Read("scripts/livrare/CITESTE.txt");

        Assert.Contains("ELibrary.App.exe", notes);
        Assert.Contains("appsettings.json", notes);
        Assert.Contains(@"%LOCALAPPDATA%\eLibrary\jurnal", notes);
    }

    [Fact]
    public void Docs_AllImagesExist()
    {
        foreach (string file in Directory.GetFiles(RepoPaths.File("docs"), "*.md"))
        {
            foreach (Match image in Regex.Matches(System.IO.File.ReadAllText(file), @"!\[[^\]]*\]\((?<path>img/[^)]+)\)"))
            {
                string path = "docs/" + image.Groups["path"].Value;
                Assert.True(System.IO.File.Exists(RepoPaths.File(path)), $"{Path.GetFileName(file)}: lipseste {path}");
            }
        }
    }

    [Fact]
    public void Lessons_HaveTheStandardSections()
    {
        string[] lessons = Directory.GetFiles(RepoPaths.File("docs"))
            .Where(f => Regex.IsMatch(Path.GetFileName(f), @"^\d\d-.+\.md$"))
            .ToArray();
        Assert.Equal(15, lessons.Length);   // Lucrarile 0-14

        foreach (string lesson in lessons)
        {
            string text = System.IO.File.ReadAllText(lesson);
            foreach (string section in new[] { "Obiectivul etapei", "Testează", "Lucrează singur", "Ce s-a schimbat" })
            {
                Assert.True(Regex.IsMatch(text, @"^## [\d.]+ " + section, RegexOptions.Multiline),
                            $"{Path.GetFileName(lesson)}: lipseste capitolul „{section}”");
            }
        }
    }

    [Fact]
    public void Manual_CoversEveryMenu()
    {
        string manual = Read("docs/anexa-b-manual-utilizare.md");

        foreach (string menu in new[] { "Catalog", "Cititori", "Împrumuturi", "Rapoarte", "Ajutor", "Fișier" })
        {
            Assert.Contains($"**{menu}**", manual);
        }
    }
}
