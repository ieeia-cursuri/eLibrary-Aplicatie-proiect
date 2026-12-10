namespace ELibrary.Core.Models;

/// <summary>
/// Starea unui exemplar (coloana exemplare.stare, constrangerea ck_exemplare_stare).
/// </summary>
public enum CopyState
{
    New,        // NOU
    Good,       // BUN
    Worn,       // UZAT
    Damaged,    // DETERIORAT
    Lost,       // PIERDUT
    Discarded   // CASAT
}

/// <summary>
/// Conversiile dintre CopyState si codurile din baza de date, plus regulile starii.
/// Metodele sunt metode de extensie: se apeleaza ca si cum ar fi ale enumerarii
/// (state.ToCode(), state.IsLendable()).
/// </summary>
public static class CopyStates
{
    private static readonly Dictionary<CopyState, string> Codes = new()
    {
        [CopyState.New] = "NOU",
        [CopyState.Good] = "BUN",
        [CopyState.Worn] = "UZAT",
        [CopyState.Damaged] = "DETERIORAT",
        [CopyState.Lost] = "PIERDUT",
        [CopyState.Discarded] = "CASAT",
    };

    /// <summary>Codul din baza de date (NOU, BUN...).</summary>
    public static string ToCode(this CopyState state) => Codes[state];

    /// <summary>Starea corespunzatoare unui cod din baza de date.</summary>
    public static CopyState FromCode(string code)
    {
        foreach (var (state, c) in Codes)
        {
            if (c == code.Trim().ToUpperInvariant()) return state;
        }
        throw new ArgumentException($"Stare necunoscuta: '{code}'.", nameof(code));
    }

    /// <summary>Numele afisat in interfata (nou, bun, uzat...).</summary>
    public static string DisplayName(this CopyState state) => state switch
    {
        CopyState.New => "nou",
        CopyState.Good => "bun",
        CopyState.Worn => "uzat",
        CopyState.Damaged => "deteriorat",
        CopyState.Lost => "pierdut",
        CopyState.Discarded => "casat",
        _ => state.ToString()
    };

    /// <summary>
    /// Exemplarele deteriorate, pierdute sau casate nu se pot imprumuta
    /// (aceeasi regula ca in trg_imprumuturi_bi si pkg_biblioteca).
    /// </summary>
    public static bool IsLendable(this CopyState state) =>
        state is CopyState.New or CopyState.Good or CopyState.Worn;
}
