namespace ELibrary.Core;

/// <summary>
/// Explicatia calificativelor date de functia PL/SQL calificativ_cititor
/// (procentul de imprumuturi returnate cu intarziere).
/// </summary>
public static class ReaderRating
{
    public static string Explain(string rating) => rating switch
    {
        "FOARTE BUN" => "toate cărțile au fost returnate la timp",
        "BUN" => "sub 20% dintre cărți au fost returnate cu întârziere",
        "SATISFĂCĂTOR" => "între 20% și 50% dintre cărți au fost returnate cu întârziere",
        "NESATISFĂCĂTOR" => "cel puțin jumătate dintre cărți au fost returnate cu întârziere",
        "FĂRĂ ISTORIC" => "nu a returnat încă nicio carte",
        _ => ""
    };

    /// <summary>Calificativele slabe se afiseaza ca avertisment.</summary>
    public static bool IsWarning(string rating) => rating is "SATISFĂCĂTOR" or "NESATISFĂCĂTOR";
}
