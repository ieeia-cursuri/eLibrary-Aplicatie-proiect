using ELibrary.Core.Models;
using ELibrary.Data;

namespace ELibrary.Tests.Data;

/// <summary>Testele Lucrarii 9: fisa cititorului, istoricul, penalitatile, incasarea.</summary>
[Collection("Baza")]
public class ReaderCardRepositoryTests
{
    private readonly ReaderCardRepository _cards = new(TestDatabase.Factory);

    [DbFact]
    public void GetCard_ReadsTheSituationAndTheRating()
    {
        ReaderCard card = _cards.GetCard(1)!;   // Popescu Andrei

        Assert.Equal("Popescu Andrei", card.FullName);
        Assert.Equal("Student", card.Category);
        Assert.Equal(3, card.MaxLoans);
        Assert.Equal(1, card.OpenLoans);         // Ion
        Assert.Equal(0, card.OverdueLoans);
        Assert.Equal(0m, card.UnpaidPenalties);
        Assert.True(card.CanBorrow);
        Assert.Equal("SATISFĂCĂTOR", card.Rating);
    }

    [DbFact]
    public void GetCard_UnpaidPenalties_BlockBorrowing()
    {
        ReaderCard card = _cards.GetCard(2)!;   // Ionescu Maria: 9,50 + 7,00 lei neplatite

        Assert.Equal(16.50m, card.UnpaidPenalties);
        Assert.False(card.CanBorrow);
        Assert.Equal("BUN", card.Rating);
    }

    [DbFact]
    public void GetCard_NoHistory_OrMissingReader()
    {
        Assert.Equal("FĂRĂ ISTORIC", _cards.GetCard(15)!.Rating);   // Zaharia Paul
        Assert.Null(_cards.GetCard(999_999));
    }

    [DbFact]
    public void GetLoanHistory_NewestFirst()
    {
        var loans = _cards.GetLoanHistory(1);

        Assert.Equal(13, loans.Count);
        LoanHistoryItem open = Assert.Single(loans, l => l.IsOpen);
        Assert.Equal("Ion", open.Title);
        Assert.Same(open, loans[0]);   // imprumutul in curs este cel mai recent
        Assert.True(loans.Zip(loans.Skip(1)).All(p => p.First.LoanDate >= p.Second.LoanDate));
    }

    [DbFact]
    public void GetPenalties_UnpaidFirst()
    {
        var penalties = _cards.GetPenalties(2);

        Assert.Equal(2, penalties.Count);
        Assert.All(penalties, p => Assert.False(p.IsPaid));
        Assert.Equal(16.50m, penalties.Sum(p => p.Amount));
        Assert.Equal(3, _cards.GetPenalties(1).Count(p => p.IsPaid));
    }

    [DbFact]
    public void PayPenalty_OnlyOnce()
    {
        PenaltyItem penalty = _cards.GetPenalties(2)[0];
        try
        {
            Assert.True(_cards.PayPenalty(penalty.PenaltyId));
            Assert.False(_cards.PayPenalty(penalty.PenaltyId));   // deja platita: 0 linii modificate

            ReaderCard card = _cards.GetCard(2)!;
            Assert.Equal(16.50m - penalty.Amount, card.UnpaidPenalties);
        }
        finally
        {
            TestDatabase.Execute("UPDATE penalitati SET data_plata = NULL WHERE pk_penalitate = :id",
                ("id", penalty.PenaltyId));
        }
    }
}
