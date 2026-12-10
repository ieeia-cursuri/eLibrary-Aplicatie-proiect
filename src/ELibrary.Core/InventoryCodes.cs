using System.Globalization;

namespace ELibrary.Core;

/// <summary>
/// Codurile de inventar ale bibliotecii: "BIB-" urmat de un numar de cel putin 4 cifre
/// (BIB-0001, BIB-0056, BIB-10000).
/// </summary>
public static class InventoryCodes
{
    public const string Prefix = "BIB-";

    /// <summary>Codul cu numarul dat: 57 → "BIB-0057".</summary>
    public static string Format(int number) => Prefix + number.ToString("D4", CultureInfo.InvariantCulture);

    /// <summary>Urmatoarele <paramref name="count"/> coduri dupa cel mai mare numar folosit.</summary>
    public static IReadOnlyList<string> Next(int lastNumber, int count) =>
        Enumerable.Range(lastNumber + 1, count).Select(Format).ToList();
}
