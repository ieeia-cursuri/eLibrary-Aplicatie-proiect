using ELibrary.Core.Models;
using ELibrary.Data;
using Oracle.ManagedDataAccess.Client;

namespace ELibrary.Tests.Data;

/// <summary>Testele Lucrarii 4: cautarea in catalog, domeniile, exemplarele.</summary>
[Collection("Baza")]
public class CatalogRepositoryTests
{
    private readonly CatalogRepository _catalog = new(TestDatabase.Factory);

    private static List<string> Titles(IEnumerable<CatalogItem> items) => items.Select(i => i.Title).ToList();

    [DbFact]
    public async Task Search_WithoutFilters_ReturnsTheWholeCatalogInRomanianOrder()
    {
        var items = await _catalog.SearchAsync(null);

        Assert.Equal(29, items.Count);
        Assert.Equal("Analiză matematică pentru ingineri", items[0].Title);
        // ordinea romaneasca: "Câinele" inaintea lui "Crima" (â vine dupa a, nu dupa z)
        var titles = Titles(items);
        Assert.True(titles.IndexOf("Câinele din Baskerville") < titles.IndexOf("Crima din Orient Express"));
    }

    [DbFact]
    public async Task Search_FindsByAuthor()
    {
        Assert.Equal(["Ion", "Pădurea spânzuraților"], Titles(await _catalog.SearchAsync("rebreanu")));
    }

    [DbTheory]
    [InlineData("morometii")]
    [InlineData("MOROMEȚII")]
    [InlineData("  romet ")]
    public async Task Search_IgnoresDiacriticsCaseAndSpaces(string text)
    {
        Assert.Equal(["Moromeții"], Titles(await _catalog.SearchAsync(text)));
    }

    [DbTheory]
    [InlineData(1, 18)]    // Literatura, cu romanele, poezia, SF-ul si romanele politiste
    [InlineData(10, 7)]    // Informatica: Baze de date + Programare
    [InlineData(12, 4)]    // Baze de date
    public async Task Search_ByDomain_IncludesTheSubdomains(int domainId, int expected)
    {
        Assert.Equal(expected, (await _catalog.SearchAsync(null, domainId)).Count);
    }

    [DbFact]
    public async Task Search_TextAndDomainTogether()
    {
        // Mihaela Ionescu are o carte de matematica (Stiinte) si una de masini electrice (Tehnica)
        Assert.Equal(2, (await _catalog.SearchAsync("ionescu")).Count);
        Assert.Equal(["Mașini electrice"], Titles(await _catalog.SearchAsync("ionescu", 3)));
    }

    [DbFact]
    public async Task Search_ReadsAllColumnsOfTheView()
    {
        CatalogItem dsc = Assert.Single(await _catalog.SearchAsync("database system concepts"));

        Assert.Equal("Abraham Silberschatz, Henry F. Korth, S. Sudarshan", dsc.Authors);
        Assert.Equal("McGraw-Hill", dsc.Publisher);
        Assert.Equal("Baze de date", dsc.Domain);
        Assert.Equal(2019, dsc.Year);
        Assert.Equal("engleză", dsc.Language);
        Assert.Equal(2, dsc.Copies);
    }

    [DbFact]
    public async Task Search_TheParameterIsNeverSqlCode()
    {
        // textul cautat ajunge la server ca valoare, nu ca parte din comanda
        Assert.Empty(await _catalog.SearchAsync("' OR 1=1 --"));
    }

    [DbFact]
    public void ConcatenatedSql_WouldBeInjectable()
    {
        // ASA NU: textul utilizatorului lipit in comanda schimba sensul comenzii
        string input = "' OR 1=1 --";
        using OracleConnection connection = TestDatabase.Factory.Open();
        using OracleCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM v_catalog WHERE titlu LIKE '%" + input + "%'";

        int count = Convert.ToInt32(command.ExecuteScalar());

        Assert.Equal(29, count);   // toate cartile, desi niciun titlu nu contine textul
    }

    [DbFact]
    public async Task GetDomains_ReturnsTheTreeInOrder()
    {
        var domains = await _catalog.GetDomainsAsync();

        Assert.Equal(13, domains.Count);
        Assert.Equal(["Literatură", "Poezie", "Polițist", "Roman", "Științifico-fantastic"],
                     domains.Take(5).Select(d => d.Name));
        Domain bd = Assert.Single(domains, d => d.Name == "Baze de date");
        Assert.Equal(3, bd.Level);
        Assert.Equal("        Baze de date", bd.DisplayName);
    }

    [DbFact]
    public async Task GetCopies_ShowsStateAndLoans()
    {
        var copies = await _catalog.GetCopiesAsync(1);   // Ion

        Assert.Equal(["BIB-0001", "BIB-0002", "BIB-0003", "BIB-0004"], copies.Select(c => c.InventoryCode));
        Assert.True(copies[0].IsOnLoan);                         // imprumut in curs
        Assert.Equal(CopyState.Discarded, copies[2].State);      // casat
        Assert.Equal(2, copies.Count(c => c.IsAvailable));
    }
}
