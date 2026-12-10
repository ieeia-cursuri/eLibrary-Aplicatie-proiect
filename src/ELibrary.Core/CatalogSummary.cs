using ELibrary.Core.Models;

namespace ELibrary.Core;

/// <summary>Rezumatul afisat sub catalog: cate carti si cate exemplare disponibile.</summary>
public static class CatalogSummary
{
    public static string Describe(IReadOnlyCollection<CatalogItem> items)
    {
        if (items.Count == 0) return "Nicio carte nu corespunde căutării.";
        int available = items.Sum(i => i.Available);
        return $"{RomanianText.Count(items.Count, "carte", "cărți")}, " +
               $"{RomanianText.Count(available, "exemplar disponibil", "exemplare disponibile")}";
    }
}
