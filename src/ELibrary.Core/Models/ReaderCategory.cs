namespace ELibrary.Core.Models;

/// <summary>Categoria unui cititor si regulile ei de imprumut (tabela categorii_cititori).</summary>
public class ReaderCategory
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int MaxLoans { get; set; }
    public int LoanDays { get; set; }
    public decimal PenaltyPerDay { get; set; }

    public override string ToString() => Name;
}
