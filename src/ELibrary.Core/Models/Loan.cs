namespace ELibrary.Core.Models;

/// <summary>
/// Un imprumut (tabela imprumuturi). Un imprumut fara data de returnare este in curs.
/// </summary>
public class Loan
{
    public int Id { get; set; }
    public int CopyId { get; set; }
    public int ReaderId { get; set; }
    public int? LibrarianId { get; set; }
    public DateTime LoanDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    /// <summary>Imprumutul este in curs (exemplarul nu a fost returnat).</summary>
    public bool IsOpen => ReturnDate is null;

    /// <summary>
    /// Zilele de intarziere la data data: pentru un imprumut in curs, fata de "azi";
    /// pentru unul incheiat, fata de data returnarii. Niciodata negative.
    /// </summary>
    public int DaysOverdue(DateTime today)
    {
        DateTime end = (ReturnDate ?? today).Date;
        return Math.Max(0, (end - DueDate.Date).Days);
    }

    /// <summary>Imprumut in curs, cu scadenta depasita.</summary>
    public bool IsOverdue(DateTime today) => IsOpen && DaysOverdue(today) > 0;
}
