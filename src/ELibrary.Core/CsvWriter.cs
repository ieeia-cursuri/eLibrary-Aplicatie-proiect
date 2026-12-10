using System.Globalization;
using System.Text;

namespace ELibrary.Core;

/// <summary>
/// Scrierea unui tabel in format CSV (valori separate prin caracterul dat, RFC 4180).
/// Pentru Excel in romana separatorul este ';', pentru ca virgula este separatorul zecimal.
/// </summary>
public static class CsvWriter
{
    /// <summary>
    /// O valoare: intre ghilimele daca contine separatorul, ghilimele sau un rand nou;
    /// ghilimelele din interior se dubleaza.
    /// </summary>
    public static string Escape(string value, char separator = ';')
    {
        bool quote = value.Contains(separator) || value.Contains('"') || value.Contains('\n') || value.Contains('\r');
        return quote ? "\"" + value.Replace("\"", "\"\"") + "\"" : value;
    }

    /// <summary>Tabelul intreg: antetul si cate o linie pentru fiecare rand, cu CRLF intre linii.</summary>
    public static string Write(IEnumerable<string> headers, IEnumerable<IEnumerable<object?>> rows,
                               CultureInfo culture, char separator = ';')
    {
        var text = new StringBuilder();
        text.Append(string.Join(separator, headers.Select(h => Escape(h, separator)))).Append("\r\n");
        foreach (IEnumerable<object?> row in rows)
        {
            text.Append(string.Join(separator, row.Select(v => Escape(Format(v, culture), separator)))).Append("\r\n");
        }
        return text.ToString();
    }

    private static string Format(object? value, CultureInfo culture) => value switch
    {
        null => "",
        decimal d => d.ToString("0.00", culture),           // 13,50 in ro-RO
        DateTime t => t.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        IFormattable f => f.ToString(null, culture),
        _ => value.ToString() ?? ""
    };
}
