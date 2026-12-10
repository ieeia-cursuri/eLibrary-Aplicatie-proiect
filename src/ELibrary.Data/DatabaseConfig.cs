using Microsoft.Extensions.Configuration;

namespace ELibrary.Data;

/// <summary>
/// Configurarea aplicatiei, citita din mai multe surse; o sursa adaugata mai tarziu
/// o suprascrie pe cea de dinainte:
///   1. appsettings.json        – valorile implicite, in repository;
///   2. appsettings.Local.json  – optional, pe calculatorul vostru (nu intra in Git);
///   3. variabilele de mediu cu prefixul ELIB_ (de exemplu ELIB_ConnectionStrings__Biblioteca,
///      unde "__" separa sectiunile) – folosite de teste si la livrare.
/// </summary>
public static class DatabaseConfig
{
    /// <summary>Numele sirului de conexiune din sectiunea ConnectionStrings.</summary>
    public const string ConnectionName = "Biblioteca";

    public static IConfiguration Load(string? baseDirectory = null, bool includeEnvironment = true)
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(baseDirectory ?? AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Local.json", optional: true);
        if (includeEnvironment)
        {
            builder.AddEnvironmentVariables("ELIB_");
        }
        return builder.Build();
    }
}
