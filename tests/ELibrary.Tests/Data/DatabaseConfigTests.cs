using Microsoft.Extensions.Configuration;
using ELibrary.Data;

namespace ELibrary.Tests.Data;

/// <summary>Configurarea: ordinea surselor si sirul de conexiune.</summary>
public class DatabaseConfigTests : IDisposable
{
    // un folder temporar, cu fisiere de configurare scrise de fiecare test
    private readonly string _folder = Directory.CreateTempSubdirectory("elib-config-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private void Write(string file, string connection) =>
        File.WriteAllText(Path.Combine(_folder, file),
            $$"""{ "ConnectionStrings": { "Biblioteca": "{{connection}}" } }""");

    [Fact]
    public void Load_ReadsAppSettingsJson()
    {
        Write("appsettings.json", "din-json");

        var config = DatabaseConfig.Load(_folder, includeEnvironment: false);

        Assert.Equal("din-json", config.GetConnectionString("Biblioteca"));
    }

    [Fact]
    public void Load_LocalFileOverridesAppSettings()
    {
        Write("appsettings.json", "din-json");
        Write("appsettings.Local.json", "din-local");

        var config = DatabaseConfig.Load(_folder, includeEnvironment: false);

        Assert.Equal("din-local", config.GetConnectionString("Biblioteca"));
    }

    [Fact]
    public void FromConfiguration_WithoutConnectionString_Throws()
    {
        var config = DatabaseConfig.Load(_folder, includeEnvironment: false);   // folder gol

        var ex = Assert.Throws<InvalidOperationException>(() => ConnectionFactory.FromConfiguration(config));
        Assert.Contains("ConnectionStrings:Biblioteca", ex.Message);
    }

    [Fact]
    public void SafeDescription_HidesThePassword()
    {
        var factory = new ConnectionFactory("User Id=bib_6403_1;Password=Bib6403_1;Data Source=localhost:1523/XEPDB1");

        string text = factory.SafeDescription();

        Assert.DoesNotContain("Bib6403_1", text);
        Assert.Contains("PASSWORD=*****", text);
        Assert.Contains("localhost:1523/XEPDB1", text);
    }
}
