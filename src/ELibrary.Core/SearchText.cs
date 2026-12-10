using System.Globalization;
using System.Text;

namespace ELibrary.Core;

/// <summary>
/// Pregatirea textului cautat: fara spatii in plus, fara diacritice, cu litere mari.
/// Astfel "morometii" gaseste "Moromeții". Baza de date aplica aceeasi transformare
/// coloanelor (vezi CatalogRepository).
/// </summary>
public static class SearchText
{
    /// <summary>Textul normalizat sau null daca nu este nimic de cautat.</summary>
    public static string? Normalize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;

        // forma descompusa (FormD) separa litera de semnul diacritic: "ț" = "t" + virgula de dedesubt
        string decomposed = text.Trim().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (char c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC).ToUpperInvariant();
    }
}
