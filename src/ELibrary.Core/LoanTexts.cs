using ELibrary.Core.Models;

namespace ELibrary.Core;

/// <summary>Textele ferestrei de imprumuturi: rezumatul listei si rezultatul unei returnari.</summary>
public static class LoanTexts
{
    /// <summary>"13 împrumuturi în curs, dintre care 6 restante".</summary>
    public static string Summary(IReadOnlyCollection<CurrentLoan> loans)
    {
        if (loans.Count == 0) return "Niciun împrumut în curs.";
        int overdue = loans.Count(l => l.IsOverdue);
        string text = RomanianText.Count(loans.Count, "împrumut în curs", "împrumuturi în curs");
        return overdue == 0 ? text : $"{text}, dintre care {RomanianText.Count(overdue, "restant", "restante")}";
    }

    /// <summary>Mesajul dupa returnare: la timp sau cu intarziere si penalitate.</summary>
    public static string Returned(string inventoryCode, int daysLate, decimal? penalty)
    {
        if (daysLate <= 0 || penalty is null) return $"{inventoryCode} a fost returnat la timp.";
        return $"{inventoryCode} a fost returnat cu {RomanianText.Count(daysLate, "zi", "zile")} întârziere: " +
               $"penalitate {penalty.Value:N2} lei.";
    }
}
