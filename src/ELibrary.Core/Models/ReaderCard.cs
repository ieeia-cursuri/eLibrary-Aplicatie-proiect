namespace ELibrary.Core.Models;

/// <summary>
/// Fisa cititorului: datele lui, regulile categoriei si situatia calculata de baza de date
/// (vederea v_situatie_cititori si functia calificativ_cititor).
/// </summary>
public record ReaderCard(
    int ReaderId,
    string FullName,
    string Category,
    string? Email,
    string? Phone,
    DateTime EnrollmentDate,
    bool IsActive,
    int MaxLoans,
    int LoanDays,
    decimal PenaltyPerDay,
    int OpenLoans,
    int OverdueLoans,
    decimal UnpaidPenalties,
    bool CanBorrow,
    string Rating);

/// <summary>Un imprumut din istoricul cititorului (in curs sau incheiat).</summary>
public record LoanHistoryItem(
    int LoanId,
    string Title,
    string InventoryCode,
    DateTime LoanDate,
    DateTime DueDate,
    DateTime? ReturnDate)
{
    public bool IsOpen => ReturnDate is null;

    /// <summary>Intarzierea: la returnare, sau pana azi pentru un imprumut in curs.</summary>
    public int DaysLate(DateTime today) => Math.Max(0, ((ReturnDate ?? today).Date - DueDate.Date).Days);

    /// <summary>"în curs", "în curs, restant de 5 zile", "returnat", "returnat cu 3 zile întârziere".</summary>
    public string StatusText(DateTime today)
    {
        int late = DaysLate(today);
        string days = RomanianText.Count(late, "zi", "zile");
        if (IsOpen) return late == 0 ? "în curs" : $"în curs, restant de {days}";
        return late == 0 ? "returnat" : $"returnat cu {days} întârziere";
    }
}

/// <summary>O penalitate a cititorului, cu imprumutul pentru care a fost emisa.</summary>
public record PenaltyItem(
    int PenaltyId,
    string Title,
    decimal Amount,
    DateTime IssueDate,
    DateTime? PaidDate)
{
    public bool IsPaid => PaidDate is not null;
    public string StatusText => IsPaid ? "plătită" : "neplătită";
}
