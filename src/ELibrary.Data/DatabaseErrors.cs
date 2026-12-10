using System.Text.RegularExpressions;
using Oracle.ManagedDataAccess.Client;

namespace ELibrary.Data;

/// <summary>
/// Explicatii pentru erorile Oracle frecvente, pe intelesul utilizatorului:
/// erorile de conexiune (Lucrarea 3) si incalcarea constrangerilor (Lucrarea 6).
/// </summary>
public static partial class DatabaseErrors
{
    [GeneratedRegex(@"ORA-(\d{5})")]
    private static partial Regex OraCode();

    // numele constrangerii din mesaj: "unique constraint (BIB_6403_1.UK_CITITORI_EMAIL) violated"
    [GeneratedRegex(@"\(([A-Z0-9_$#""]+)\.([A-Z0-9_$#""]+)\)")]
    private static partial Regex Constraint();

    /// <summary>
    /// Mesajele pentru constrangerile pe care utilizatorul le poate incalca din interfata.
    /// Cheia este numele constrangerii din sql/01_schema.sql, cu litere mari.
    /// </summary>
    private static readonly Dictionary<string, string> ConstraintMessages = new(StringComparer.OrdinalIgnoreCase)
    {
        ["UK_CITITORI_EMAIL"] = "Există deja un cititor cu această adresă de e-mail.",
        ["FK_IMPRUMUTURI_CITITOR"] = "Cititorul are împrumuturi înregistrate și nu poate fi șters. Îl puteți marca inactiv.",
        ["FK_REZERVARI_CITITOR"] = "Cititorul are rezervări înregistrate și nu poate fi șters. Îl puteți marca inactiv.",
        ["FK_CITITORI_CATEGORIE"] = "Categoria aleasă nu există.",
        ["UK_CARTI_ISBN"] = "Există deja o carte cu acest ISBN.",
        ["FK_CA_AUTOR"] = "Unul dintre autorii aleși nu există.",
        ["UK_EXEMPLARE_COD"] = "Codul de inventar este folosit deja de alt exemplar.",
    };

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
            if (e is OracleException { Number: > 0 } oracle)
            {
                // ORA-24381 ("error(s) in array DML", Lucrarea 8): codul util este al liniei care a esuat,
                // in colectia Errors (cu ArrayBindIndex = pozitia liniei in tablou)
                OracleError? row = oracle.Errors.Cast<OracleError>().FirstOrDefault(r => r.ArrayBindIndex >= 0);
                code = row?.Number ?? oracle.Number;
            }
            else
            {
                Match m = OraCode().Match(e.Message);
                if (m.Success) code = int.Parse(m.Groups[1].Value);
            }
        }
        return code;
    }

    /// <summary>
    /// Numele constrangerii incalcate (ORA-00001, ORA-02290, ORA-02291, ORA-02292), fara schema:
    /// "UK_CITITORI_EMAIL". Null daca eroarea nu priveste o constrangere.
    /// </summary>
    public static string? ConstraintName(Exception ex)
    {
        for (Exception? e = ex; e != null; e = e.InnerException)
        {
            Match m = Constraint().Match(e.Message);
            if (m.Success) return m.Groups[2].Value.Trim('"');
        }
        return null;
    }

    /// <summary>
    /// Eroare ridicata de codul PL/SQL cu RAISE_APPLICATION_ERROR (codurile -20000...-20999).
    /// Mesajul ei este scris pentru utilizator, in pachetul pkg_biblioteca.
    /// </summary>
    public static bool IsApplicationError(Exception ex) => OracleCode(ex) is >= 20000 and <= 20999;

    /// <summary>Mesajul pentru utilizator.</summary>
    public static string Describe(Exception ex)
    {
        // ORA-20205: Împrumut refuzat: cititor inactiv.\nORA-06512: at "BIB_6403_1.PKG_BIBLIOTECA", line 30 ...
        // pastram doar textul din PL/SQL, fara cod si fara stiva de apeluri (ORA-06512)
        if (IsApplicationError(ex))
        {
            string first = Innermost(ex).Message.Split('\n')[0];
            return Regex.Replace(first, @"^ORA-\d{5}:\s*", "").Trim();
        }

        if (ConstraintName(ex) is string name && ConstraintMessages.TryGetValue(name, out string? message))
            return message;

        int? code = OracleCode(ex);
        return code switch
        {
            1 => $"Valoarea există deja (constrângerea {ConstraintName(ex)}).",
            1400 => "Lipsește o valoare obligatorie (ORA-01400).",
            2290 => $"Valoarea nu respectă regula {ConstraintName(ex)} (ORA-02290).",
            2291 => $"Valoarea trimisă nu există în tabela părinte ({ConstraintName(ex)}).",
            2292 => $"Înregistrarea este folosită în altă tabelă ({ConstraintName(ex)}) și nu poate fi ștearsă.",
            1017 => "Utilizatorul sau parola sunt greșite (ORA-01017). Verificați șirul de conexiune din appsettings.json.",
            12514 => "Serverul nu cunoaște serviciul cerut (ORA-12514). Verificați numele serviciului (XEPDB1).",
            // ORA-50232 ("Network Transport"): asa raporteaza ODP.NET pe Linux un port pe care nu asculta nimeni
            12541 or 12543 or 12545 or 50201 or 50232 =>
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
