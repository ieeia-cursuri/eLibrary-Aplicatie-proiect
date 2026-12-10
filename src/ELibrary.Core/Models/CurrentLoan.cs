namespace ELibrary.Core.Models;

/// <summary>Un imprumut in curs, asa cum il arata vederea v_imprumuturi_curente.</summary>
public record CurrentLoan(
    int LoanId,
    string Reader,
    string Title,
    string InventoryCode,
    DateTime LoanDate,
    DateTime DueDate,
    int DaysOverdue)
{
    public bool IsOverdue => DaysOverdue > 0;
}
