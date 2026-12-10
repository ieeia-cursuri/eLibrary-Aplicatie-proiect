using System.Data;
using ELibrary.Core;
using ELibrary.Core.Models;
using Oracle.ManagedDataAccess.Client;

namespace ELibrary.Data;

/// <summary>
/// Imprumuturile: lista celor in curs si operatiile, facute numai prin pachetul
/// pkg_biblioteca (PLAN.md, decizia 11). Regulile bibliotecii raman in baza de date;
/// aplicatia doar apeleaza procedurile si afiseaza mesajele lor.
/// </summary>
public class LoanRepository(ConnectionFactory database)
{
    private const string Plain = "TRANSLATE(UPPER({0}), 'ĂÂÎȘȚŞŢÉÈÖÜ', 'AAISTSTEEOU')";

    /// <summary>Imprumuturile in curs (restantele primele), optional filtrate dupa cititor, titlu sau cod.</summary>
    public IReadOnlyList<CurrentLoan> GetCurrentLoans(string? text = null)
    {
        using OracleConnection connection = database.Open();
        using OracleCommand command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = $"""
            SELECT pk_imprumut, cititor, titlu, cod_inventar, data_imprumut, data_scadenta, zile_intarziere
            FROM   v_imprumuturi_curente
            WHERE  :text IS NULL
               OR  {string.Format(Plain, "cititor")} LIKE '%' || :text || '%'
               OR  {string.Format(Plain, "titlu")} LIKE '%' || :text || '%'
               OR  UPPER(cod_inventar) LIKE '%' || :text || '%'
            ORDER  BY zile_intarziere DESC, data_scadenta, cod_inventar
            """;
        command.Parameters.Add("text", OracleDbType.Varchar2).Value = SearchText.Normalize(text).DbValue();

        var loans = new List<CurrentLoan>();
        using OracleDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            loans.Add(new CurrentLoan(
                reader.GetInt("pk_imprumut"),
                reader.GetString("cititor"),
                reader.GetString("titlu"),
                reader.GetString("cod_inventar"),
                reader.GetDate("data_imprumut"),
                reader.GetDate("data_scadenta"),
                reader.GetInt("zile_intarziere")));
        }
        return loans;
    }

    /// <summary>
    /// Functia pkg_biblioteca.poate_imprumuta: "DA" sau motivul pentru care
    /// cititorul nu poate imprumuta acum ("cititor inactiv", "are penalități neplătite"...).
    /// </summary>
    public string CanBorrow(int readerId)
    {
        using OracleConnection connection = database.Open();
        using OracleCommand command = connection.CreateCommand();
        command.CommandType = CommandType.StoredProcedure;   // CommandText este numele subprogramului
        command.CommandText = "pkg_biblioteca.poate_imprumuta";
        command.BindByName = true;

        // valoarea intoarsa de o functie este un parametru cu directia ReturnValue
        OracleParameter result = command.Parameters.Add("rezultat", OracleDbType.Varchar2, 200);
        result.Direction = ParameterDirection.ReturnValue;
        command.Parameters.Add("p_pk_cititor", OracleDbType.Int32).Value = readerId;

        command.ExecuteNonQuery();
        return result.Value.ToString()!;
    }

    /// <summary>Procedura pkg_biblioteca.imprumuta: imprumuta exemplarul cititorului cu e-mailul dat.</summary>
    public void Lend(string inventoryCode, string readerEmail, int librarianId)
    {
        using OracleConnection connection = database.Open();
        using OracleCommand command = Procedure(connection, "pkg_biblioteca.imprumuta");
        command.Parameters.Add("p_cod_inventar", OracleDbType.Varchar2).Value = inventoryCode.Trim().ToUpperInvariant();
        command.Parameters.Add("p_email", OracleDbType.Varchar2).Value = readerEmail.Trim();
        command.Parameters.Add("p_pk_bibliotecar", OracleDbType.Int32).Value = librarianId;
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// Procedura pkg_biblioteca.returneaza. Pachetul calculeaza si inregistreaza penalitatea
    /// pentru intarziere; o citim dupa returnare, ca sa o aratam bibliotecarului.
    /// </summary>
    public ReturnResult Return(string inventoryCode)
    {
        string code = inventoryCode.Trim().ToUpperInvariant();
        using OracleConnection connection = database.Open();

        // imprumutul in curs al exemplarului (daca nu exista, pachetul raspunde cu ORA-20206)
        int? loanId = null;
        using (OracleCommand find = connection.CreateCommand())
        {
            find.CommandText = """
                SELECT i.pk_imprumut
                FROM   imprumuturi i JOIN exemplare e ON e.pk_exemplar = i.pk_exemplar
                WHERE  e.cod_inventar = :cod AND i.data_returnare IS NULL
                """;
            find.Parameters.Add("cod", OracleDbType.Varchar2).Value = code;
            object? value = find.ExecuteScalar();   // prima coloana din prima linie, sau null
            if (value is not null) loanId = Convert.ToInt32(value);
        }

        using (OracleCommand command = Procedure(connection, "pkg_biblioteca.returneaza"))
        {
            command.Parameters.Add("p_cod_inventar", OracleDbType.Varchar2).Value = code;
            command.ExecuteNonQuery();
        }

        using OracleCommand penalty = connection.CreateCommand();
        penalty.CommandText = """
            SELECT i.data_returnare - i.data_scadenta AS zile, p.suma
            FROM   imprumuturi i LEFT JOIN penalitati p ON p.pk_imprumut = i.pk_imprumut
            WHERE  i.pk_imprumut = :id
            """;
        penalty.Parameters.Add("id", OracleDbType.Int32).Value = loanId!.Value;   // aici exista: altfel pachetul ar fi refuzat
        using OracleDataReader reader = penalty.ExecuteReader();
        reader.Read();
        return new ReturnResult(code, Math.Max(0, reader.GetInt("zile")), reader.GetNullableDecimal("suma"));
    }

    /// <summary>Procedura pkg_biblioteca.prelungeste; intoarce noua scadenta.</summary>
    public DateTime Extend(string inventoryCode, int days = 7)
    {
        string code = inventoryCode.Trim().ToUpperInvariant();
        using OracleConnection connection = database.Open();
        using (OracleCommand command = Procedure(connection, "pkg_biblioteca.prelungeste"))
        {
            command.Parameters.Add("p_cod_inventar", OracleDbType.Varchar2).Value = code;
            command.Parameters.Add("p_zile", OracleDbType.Int32).Value = days;
            command.ExecuteNonQuery();
        }

        using OracleCommand due = connection.CreateCommand();
        due.CommandText = """
            SELECT i.data_scadenta
            FROM   imprumuturi i JOIN exemplare e ON e.pk_exemplar = i.pk_exemplar
            WHERE  e.cod_inventar = :cod AND i.data_returnare IS NULL
            """;
        due.Parameters.Add("cod", OracleDbType.Varchar2).Value = code;
        return (DateTime)due.ExecuteScalar()!;
    }

    // o comanda care apeleaza o procedura stocata, cu parametrii legati dupa nume
    private static OracleCommand Procedure(OracleConnection connection, string name)
    {
        OracleCommand command = connection.CreateCommand();
        command.CommandType = CommandType.StoredProcedure;
        command.CommandText = name;
        command.BindByName = true;
        return command;
    }
}

