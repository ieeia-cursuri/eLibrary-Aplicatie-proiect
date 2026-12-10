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

    [Fact]
    public void App_HasVersion1_0_0()
    {
        // Lucrarea 13: versiunea livrata, comuna tuturor proiectelor
        var common = XDocument.Load(RepoPaths.File("Directory.Build.props"));

        Assert.Equal("1.0.0", Property(common, "Version"));
        Assert.Equal("eLibrary", Property(common, "Product"));
        Assert.Equal("embedded", Property(common, "DebugType"));
    }

    [Fact]
    public void PublishProfile_MakesASingleSelfContainedExe()
    {
        var profile = XDocument.Load(RepoPaths.File("src/ELibrary.App/Properties/PublishProfiles/win-x64.pubxml"));

        Assert.Equal("Release", Property(profile, "Configuration"));
        Assert.Equal("win-x64", Property(profile, "RuntimeIdentifier"));
        Assert.Equal("true", Property(profile, "SelfContained"));
        Assert.Equal("true", Property(profile, "PublishSingleFile"));
        Assert.Equal(@"..\..\publish\win-x64\", Property(profile, "PublishDir"));
    }

    [Fact]
    public void PublishFolder_IsNotCommitted()
    {
        string[] ignored = System.IO.File.ReadAllLines(RepoPaths.File(".gitignore"));
        Assert.Contains("publish/", ignored);
    }

    // valoarea unei proprietati MSBuild (<PropertyGroup><Nume>valoare</Nume>)
    private static string? Property(XDocument project, string name) =>
        project.Descendants(name).FirstOrDefault()?.Value;
}
