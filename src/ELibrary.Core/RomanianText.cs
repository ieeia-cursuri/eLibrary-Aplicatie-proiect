namespace ELibrary.Core;

/// <summary>
/// Texte in romana care depind de un numar: "1 carte", "2 cărți", "20 de cărți".
/// In romana, de la 20 in sus (si la 0) apare "de", cu exceptia numerelor ale caror
/// ultime doua cifre sunt intre 01 si 19 (101 cărți, 119 cărți, dar 120 de cărți).
/// </summary>
public static class RomanianText
{
    public static string Count(int n, string singular, string plural)
    {
        if (n == 1) return $"1 {singular}";
        int lastTwo = Math.Abs(n) % 100;
        bool withDe = n == 0 || lastTwo == 0 || lastTwo >= 20;
        return withDe ? $"{n} de {plural}" : $"{n} {plural}";
    }
}
