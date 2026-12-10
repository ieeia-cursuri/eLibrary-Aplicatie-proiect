using System.Xml.Linq;

namespace ELibrary.Tests;

/// <summary>
/// Testele Lucrarii 1: solutia are proiectele asteptate, iar aplicatia este
/// o aplicatie Windows Forms pentru .NET 10.
/// </summary>
public class SolutionStructureTests
{
    [Fact]
    public void Solution_ContainsTheAppAndTheTests()
    {
        string solution = System.IO.File.ReadAllText(RepoPaths.File("ELibrary.slnx"));

        Assert.Contains("src/ELibrary.App/ELibrary.App.csproj", solution);
        Assert.Contains("tests/ELibrary.Tests/ELibrary.Tests.csproj", solution);
    }

    [Fact]
    public void Core_DependsOnNothing()
    {
        // modelul domeniului nu are referinte la alte proiecte si nici pachete NuGet
        var project = XDocument.Load(RepoPaths.File("src/ELibrary.Core/ELibrary.Core.csproj"));

        Assert.Equal("net10.0", Property(project, "TargetFramework"));
        Assert.Empty(project.Descendants("ProjectReference"));
        Assert.Empty(project.Descendants("PackageReference"));
    }

    [Fact]
    public void App_IsAWindowsFormsApplicationForDotNet10()
    {
        var project = XDocument.Load(RepoPaths.File("src/ELibrary.App/ELibrary.App.csproj"));

        Assert.Equal("WinExe", Property(project, "OutputType"));
        Assert.Equal("net10.0-windows", Property(project, "TargetFramework"));
        Assert.Equal("true", Property(project, "UseWindowsForms"));
    }

    [Theory]
    [InlineData("src/ELibrary.App/Program.cs")]
    [InlineData("src/ELibrary.App/MainForm.cs")]
    [InlineData("src/ELibrary.App/MainForm.Designer.cs")]
    public void App_HasTheMainWindowFiles(string path)
    {
        Assert.True(System.IO.File.Exists(RepoPaths.File(path)), $"lipseste {path}");
    }

    [Fact]
    public void Tests_DoNotDependOnWindows()
    {
        // testele trebuie sa ruleze si pe Linux (GitHub Actions)
        var project = XDocument.Load(RepoPaths.File("tests/ELibrary.Tests/ELibrary.Tests.csproj"));

        Assert.Equal("net10.0", Property(project, "TargetFramework"));
        Assert.DoesNotContain(project.Descendants("ProjectReference"),
            r => ((string?)r.Attribute("Include") ?? "").Contains("ELibrary.App"));
    }

    // valoarea unei proprietati MSBuild (<PropertyGroup><Nume>valoare</Nume>)
    private static string? Property(XDocument project, string name) =>
        project.Descendants(name).FirstOrDefault()?.Value;
}
