using System.Text.RegularExpressions;
using Oracle.ManagedDataAccess.Client;

namespace ELibrary.Data;

/// <summary>
/// Explicatii pentru erorile de conexiune frecvente, pe intelesul utilizatorului.
/// </summary>
public static partial class DatabaseErrors
{
    [GeneratedRegex(@"ORA-(\d{5})")]
    private static partial Regex OraCode();

    /// <summary>
    /// Codul Oracle cel mai precis al unei erori. ODP.NET raporteaza o conexiune esuata
    /// ca ORA-50201 ("Failed to connect to server"), iar cauza reala (ORA-12541, ORA-12514...)
    /// este in mesajul unei exceptii interioare (InnerException): o cautam pe cea mai adanca.
    /// </summary>
    public static int? OracleCode(Exception ex)
    {
        int? code = null;
        for (Exception? e = ex; e != null; e = e.InnerException)
        {
            if (e is OracleException { Number: > 0 } oracle) code = oracle.Number;
            Match m = OraCode().Match(e.Message);
            if (m.Success) code = int.Parse(m.Groups[1].Value);
        }
        return code;
    }

    /// <summary>Mesajul pentru utilizator.</summary>
    public static string Describe(Exception ex)
    {
        int? code = OracleCode(ex);
        return code switch
        {
            1017 => "Utilizatorul sau parola sunt greșite (ORA-01017). Verificați șirul de conexiune din appsettings.json.",
            12514 => "Serverul nu cunoaște serviciul cerut (ORA-12514). Verificați numele serviciului (XEPDB1).",
            12541 or 12543 or 12545 or 50201 =>
                $"Serverul nu răspunde (ORA-{code}). Porniți baza (docker compose up -d) și verificați portul.",
            int c => $"Eroare Oracle ORA-{c:00000}: {Innermost(ex).Message.Split('\n')[0]}",
            null => ex.Message
        };
    }

    private static Exception Innermost(Exception ex)
    {
        while (ex.InnerException != null) ex = ex.InnerException;
        return ex;
    }
}
