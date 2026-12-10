using ELibrary.Core.Models;
using Oracle.ManagedDataAccess.Client;

namespace ELibrary.Data;

/// <summary>
/// Fisa cititorului: datele si situatia lui (master), istoricul imprumuturilor
/// si penalitatile (detaliile), plus incasarea unei penalitati.
/// </summary>
public class ReaderCardRepository(ConnectionFactory database)
{
    /// <summary>
    /// Fisa cititorului, sau null daca nu exista. Situatia vine din vederea v_situatie_cititori,
    /// iar calificativul din functia PL/SQL calificativ_cititor, apelata direct in SELECT.
    /// </summary>
    public ReaderCard? GetCard(int readerId)
    {
        using OracleConnection connection = database.Open();
        using OracleCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT c.pk_cititor, c.nume || ' ' || c.prenume AS nume_complet, k.denumire AS categorie,
                   c.email, c.telefon, c.data_inscriere, c.activ,
                   k.nr_max_imprumuturi, k.zile_imprumut, k.penalitate_zi,
                   s.in_curs, s.restante, s.penalitati_neplatite, s.poate_imprumuta,
                   calificativ_cititor(c.pk_cititor) AS calificativ
            FROM   cititori c
                   JOIN categorii_cititori k  ON k.pk_categorie = c.pk_categorie
                   JOIN v_situatie_cititori s ON s.pk_cititor = c.pk_cititor
            WHERE  c.pk_cititor = :id
            """;
        command.Parameters.Add("id", OracleDbType.Int32).Value = readerId;

        using OracleDataReader reader = command.ExecuteReader();
        if (!reader.Read()) return null;
        return new ReaderCard(
            ReaderId: reader.GetInt("pk_cititor"),
            FullName: reader.GetString("nume_complet"),
            Category: reader.GetString("categorie"),
            Email: reader.GetNullableString("email"),
            Phone: reader.GetNullableString("telefon"),
            EnrollmentDate: reader.GetDate("data_inscriere"),
            IsActive: reader.GetString("activ") == "D",
            MaxLoans: reader.GetInt("nr_max_imprumuturi"),
            LoanDays: reader.GetInt("zile_imprumut"),
            PenaltyPerDay: reader.GetNullableDecimal("penalitate_zi") ?? 0,
            OpenLoans: reader.GetInt("in_curs"),
            OverdueLoans: reader.GetInt("restante"),
            UnpaidPenalties: reader.GetNullableDecimal("penalitati_neplatite") ?? 0,
            CanBorrow: reader.GetString("poate_imprumuta") == "DA",
            Rating: reader.GetString("calificativ"));
    }

    /// <summary>Toate imprumuturile cititorului, cele mai noi primele.</summary>
    public IReadOnlyList<LoanHistoryItem> GetLoanHistory(int readerId)
    {
        using OracleConnection connection = database.Open();
        using OracleCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT i.pk_imprumut, c.titlu, e.cod_inventar, i.data_imprumut, i.data_scadenta, i.data_returnare
            FROM   imprumuturi i
                   JOIN exemplare e ON e.pk_exemplar = i.pk_exemplar
                   JOIN carti c     ON c.pk_carte = e.pk_carte
            WHERE  i.pk_cititor = :id
            ORDER  BY i.data_imprumut DESC, i.pk_imprumut DESC
            """;
        command.Parameters.Add("id", OracleDbType.Int32).Value = readerId;

        var loans = new List<LoanHistoryItem>();
        using OracleDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            loans.Add(new LoanHistoryItem(
                reader.GetInt("pk_imprumut"),
                reader.GetString("titlu"),
                reader.GetString("cod_inventar"),
                reader.GetDate("data_imprumut"),
                reader.GetDate("data_scadenta"),
                reader.GetNullableDate("data_returnare")));
        }
        return loans;
    }

    /// <summary>Penalitatile cititorului: neplatitele primele, apoi dupa data emiterii.</summary>
    public IReadOnlyList<PenaltyItem> GetPenalties(int readerId)
    {
        using OracleConnection connection = database.Open();
        using OracleCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT p.pk_penalitate, c.titlu, p.suma, p.data_emitere, p.data_plata
            FROM   penalitati p
                   JOIN imprumuturi i ON i.pk_imprumut = p.pk_imprumut
                   JOIN exemplare e   ON e.pk_exemplar = i.pk_exemplar
                   JOIN carti c       ON c.pk_carte = e.pk_carte
            WHERE  i.pk_cititor = :id
            ORDER  BY CASE WHEN p.data_plata IS NULL THEN 0 ELSE 1 END, p.data_emitere DESC
            """;
        command.Parameters.Add("id", OracleDbType.Int32).Value = readerId;

        var penalties = new List<PenaltyItem>();
        using OracleDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            penalties.Add(new PenaltyItem(
                reader.GetInt("pk_penalitate"),
                reader.GetString("titlu"),
                reader.GetNullableDecimal("suma") ?? 0,
                reader.GetDate("data_emitere"),
                reader.GetNullableDate("data_plata")));
        }
        return penalties;
    }

    /// <summary>
    /// Incaseaza penalitatea azi. Conditia "data_plata IS NULL" face comanda sigura cand doi
    /// bibliotecari incaseaza aceeasi penalitate: al doilea modifica 0 linii si primeste false.
    /// </summary>
    public bool PayPenalty(int penaltyId)
    {
        using OracleConnection connection = database.Open();
        using OracleCommand command = connection.CreateCommand();
        command.CommandText = """
            UPDATE penalitati
            SET    data_plata = TRUNC(SYSDATE)
            WHERE  pk_penalitate = :id
            AND    data_plata IS NULL
            """;
        command.Parameters.Add("id", OracleDbType.Int32).Value = penaltyId;
        return command.ExecuteNonQuery() == 1;
    }
}
