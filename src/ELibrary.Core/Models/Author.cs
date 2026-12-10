namespace ELibrary.Core.Models;

/// <summary>Un autor (tabela autori).</summary>
public class Author
{
    public int Id { get; set; }
    public required string LastName { get; set; }
    public string? FirstName { get; set; }
    public int? BirthYear { get; set; }
    public int? DeathYear { get; set; }
    public string? Country { get; set; }

    /// <summary>Numele complet, in ordinea de pe coperta: "Liviu Rebreanu".</summary>
    public string FullName => string.IsNullOrWhiteSpace(FirstName) ? LastName : $"{FirstName} {LastName}";

    /// <summary>Anii de viata, ca in catalog: "1885–1944", "n. 1937" sau sir vid.</summary>
    public string LifeSpan => (BirthYear, DeathYear) switch
    {
        (int b, int d) => $"{b}–{d}",
        (int b, null) => $"n. {b}",
        _ => ""
    };

    public override string ToString() => FullName;
}
