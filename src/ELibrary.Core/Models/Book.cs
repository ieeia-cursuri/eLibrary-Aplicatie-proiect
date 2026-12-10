namespace ELibrary.Core.Models;

/// <summary>
/// O carte din catalog (tabela carti). Se imprumuta exemplarele ei (Copy), nu cartea.
/// </summary>
public class Book
{
    public int Id { get; set; }
    public string? Isbn { get; set; }

    /// <summary>
    /// Titlul, fara spatii la inceput si la sfarsit. Cuvantul cheie "field" (C# 14)
    /// inseamna campul generat de compilator pentru proprietate.
    /// </summary>
    public required string Title
    {
        get;
        set => field = value.Trim();
    }

    public int? PublisherId { get; set; }
    public int DomainId { get; set; }
    public int? Year { get; set; }
    public int? Pages { get; set; }
    public string Language { get; set; } = "română";

    /// <summary>Autorii, in ordinea de pe coperta (carti_autori.ordine).</summary>
    public List<Author> Authors { get; } = [];

    /// <summary>Exemplarele cartii.</summary>
    public List<Copy> Copies { get; } = [];

    /// <summary>Autorii, separati prin virgula: "Abraham Silberschatz, Henry F. Korth".</summary>
    public string AuthorNames => string.Join(", ", Authors.Select(a => a.FullName));

    /// <summary>Cate exemplare se pot imprumuta (starea le permite si nu sunt imprumutate).</summary>
    public int AvailableCopies => Copies.Count(c => c.State.IsLendable() && !c.IsOnLoan);

    public override string ToString() => Year is null ? Title : $"{Title} ({Year})";
}
