namespace ELibrary.Core.Models;

/// <summary>Un exemplar fizic al unei carti (tabela exemplare).</summary>
public class Copy
{
    public int Id { get; set; }

    /// <summary>Codul de inventar, unic: "BIB-0001".</summary>
    public required string InventoryCode { get; set; }

    public int BookId { get; set; }
    public DateTime? AcquisitionDate { get; set; }
    public decimal? Price { get; set; }
    public CopyState State { get; set; } = CopyState.Good;
    public string? Shelf { get; set; }

    /// <summary>Exemplarul are un imprumut in curs (calculat de baza de date).</summary>
    public bool IsOnLoan { get; set; }

    /// <summary>Exemplarul se poate imprumuta acum.</summary>
    public bool IsAvailable => State.IsLendable() && !IsOnLoan;

    /// <summary>Situatia exemplarului, pentru afisare: disponibil, imprumutat, indisponibil (casat).</summary>
    public string StatusText =>
        !State.IsLendable() ? $"indisponibil ({State.DisplayName()})" :
        IsOnLoan ? "împrumutat" : "disponibil";

    public override string ToString() => InventoryCode;
}
