namespace ELibrary.Core.Models;

/// <summary>
/// O carte noua, asa cum o completeaza bibliotecarul: datele cartii, autorii (in ordine)
/// si exemplarele cumparate. Se salveaza in trei tabele: carti, carti_autori, exemplare.
/// </summary>
public class NewBook
{
    public string Title { get; set; } = "";
    public string? Isbn { get; set; }
    public int? PublisherId { get; set; }
    public int DomainId { get; set; }
    public int? Year { get; set; }
    public int? Pages { get; set; }
    public string Language { get; set; } = "română";

    /// <summary>Autorii, in ordinea de pe coperta (coloana carti_autori.ordine).</summary>
    public List<int> AuthorIds { get; } = [];

    /// <summary>Cate exemplare se adauga; toate au acelasi pret, raft si data.</summary>
    public int CopyCount { get; set; } = 1;
    public decimal? Price { get; set; }
    public string? Shelf { get; set; }
    public DateTime AcquisitionDate { get; set; } = DateTime.Today;
}

/// <summary>Rezultatul salvarii: cheia cartii si codurile de inventar ale exemplarelor.</summary>
public record NewBookResult(int BookId, IReadOnlyList<string> InventoryCodes);

/// <summary>O editura, pentru liste.</summary>
public record Publisher(int Id, string Name)
{
    public override string ToString() => Name;
}

/// <summary>Un autor, pentru liste: "Rebreanu Liviu".</summary>
public record AuthorItem(int Id, string LastName, string? FirstName)
{
    public string FullName => $"{LastName} {FirstName}".Trim();
    public override string ToString() => FullName;
}
