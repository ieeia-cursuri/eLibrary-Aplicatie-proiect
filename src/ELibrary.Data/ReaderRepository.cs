using ELibrary.Core;
using ELibrary.Core.Models;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

namespace ELibrary.Data;

/// <summary>
/// Depozitul cititorilor: lista, citirea unui cititor, adaugarea, modificarea, stergerea.
/// Erorile bazei de date (e-mail duplicat, cititor cu imprumuturi) ajung la apelant
/// ca OracleException; DatabaseErrors.Describe le traduce.
/// </summary>
public class ReaderRepository(ConnectionFactory database)
{
    private const string Plain = "TRANSLATE(UPPER({0}), 'ĂÂÎȘȚŞŢÉÈÖÜ', 'AAISTSTEEOU')";

    /// <summary>Categoriile de cititori, in ordinea cheii.</summary>
    public IReadOnlyList<ReaderCategory> GetCategories()
    {
        using OracleConnection connection = database.Open();
        using OracleCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT pk_categorie, denumire, nr_max_imprumuturi, zile_imprumut, penalitate_zi
            FROM   categorii_cititori
            ORDER  BY pk_categorie
            """;
        var categories = new List<ReaderCategory>();
        using OracleDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            categories.Add(new ReaderCategory
            {
                Id = reader.GetInt("pk_categorie"),
                Name = reader.GetString("denumire"),
                MaxLoans = reader.GetInt("nr_max_imprumuturi"),
                LoanDays = reader.GetInt("zile_imprumut"),
                PenaltyPerDay = reader.GetNullableDecimal("penalitate_zi") ?? 0
            });
        }
        return categories;
    }

    /// <summary>Cititorii al caror nume contine textul; implicit doar cei activi.</summary>
    public IReadOnlyList<ReaderRow> Search(string? text, bool includeInactive = false)
    {
        using OracleConnection connection = database.Open();
        using OracleCommand command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = $"""
            SELECT c.pk_cititor, c.nume, c.prenume, k.denumire AS categorie, c.email, c.telefon,
                   c.data_inscriere, c.activ
            FROM   cititori c
                   JOIN categorii_cititori k ON k.pk_categorie = c.pk_categorie
            WHERE  (:text IS NULL OR {string.Format(Plain, "c.nume || ' ' || c.prenume")} LIKE '%' || :text || '%')
            AND    (:toti = 1 OR c.activ = 'D')
            ORDER  BY NLSSORT(c.nume, 'NLS_SORT=ROMANIAN'), NLSSORT(c.prenume, 'NLS_SORT=ROMANIAN')
            """;
        command.Parameters.Add("text", OracleDbType.Varchar2).Value = SearchText.Normalize(text).DbValue();
        command.Parameters.Add("toti", OracleDbType.Int32).Value = includeInactive ? 1 : 0;

        var rows = new List<ReaderRow>();
        using OracleDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            rows.Add(new ReaderRow(
                reader.GetInt("pk_cititor"),
                reader.GetString("nume"),
                reader.GetString("prenume"),
                reader.GetString("categorie"),
                reader.GetNullableString("email"),
                reader.GetNullableString("telefon"),
                reader.GetDate("data_inscriere"),
                reader.GetString("activ") == "D"));
        }
        return rows;
    }

    /// <summary>Cititorul cu cheia data, sau null daca nu exista.</summary>
    public Reader? GetById(int id)
    {
        using OracleConnection connection = database.Open();
        using OracleCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT pk_cititor, nume, prenume, email, telefon, data_nasterii, data_inscriere, pk_categorie, activ
            FROM   cititori
            WHERE  pk_cititor = :id
            """;
        command.Parameters.Add("id", OracleDbType.Int32).Value = id;

        using OracleDataReader reader = command.ExecuteReader();
        if (!reader.Read()) return null;
        return new Reader
        {
            Id = reader.GetInt("pk_cititor"),
            LastName = reader.GetString("nume"),
            FirstName = reader.GetString("prenume"),
            Email = reader.GetNullableString("email"),
            Phone = reader.GetNullableString("telefon"),
            BirthDate = reader.GetNullableDate("data_nasterii"),
            EnrollmentDate = reader.GetDate("data_inscriere"),
            CategoryId = reader.GetInt("pk_categorie"),
            IsActive = reader.GetString("activ") == "D"
        };
    }

    /// <summary>
    /// Adauga cititorul si intoarce cheia generata de baza de date
    /// (coloana IDENTITY, citita cu RETURNING ... INTO).
    /// </summary>
    public int Insert(Reader reader)
    {
        using OracleConnection connection = database.Open();
        using OracleCommand command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            INSERT INTO cititori (nume, prenume, email, telefon, data_nasterii, data_inscriere, pk_categorie, activ)
            VALUES (:nume, :prenume, :email, :telefon, :data_nasterii, :data_inscriere, :pk_categorie, :activ)
            RETURNING pk_cititor INTO :id
            """;
        AddParameters(command, reader);
        OracleParameter id = command.Parameters.Add("id", OracleDbType.Int32, System.Data.ParameterDirection.Output);

        command.ExecuteNonQuery();   // fara tranzactie explicita: comanda se confirma automat (autocommit)
        return ((OracleDecimal)id.Value).ToInt32();
    }

    /// <summary>Modifica cititorul; intoarce false daca nu mai exista.</summary>
    public bool Update(Reader reader)
    {
        using OracleConnection connection = database.Open();
        using OracleCommand command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            UPDATE cititori
            SET    nume = :nume, prenume = :prenume, email = :email, telefon = :telefon,
                   data_nasterii = :data_nasterii, data_inscriere = :data_inscriere,
                   pk_categorie = :pk_categorie, activ = :activ
            WHERE  pk_cititor = :id
            """;
        AddParameters(command, reader);
        command.Parameters.Add("id", OracleDbType.Int32).Value = reader.Id;
        return command.ExecuteNonQuery() == 1;   // numarul de linii modificate
    }

    /// <summary>
    /// Sterge cititorul; intoarce false daca nu exista. Un cititor cu imprumuturi sau
    /// rezervari nu se poate sterge: Oracle raspunde cu ORA-02292 (cheie straina).
    /// </summary>
    public bool Delete(int id)
    {
        using OracleConnection connection = database.Open();
        using OracleCommand command = connection.CreateCommand();
        command.CommandText = "DELETE FROM cititori WHERE pk_cititor = :id";
        command.Parameters.Add("id", OracleDbType.Int32).Value = id;
        return command.ExecuteNonQuery() == 1;
    }

    // parametrii comuni pentru INSERT si UPDATE; textele goale devin NULL
    private static void AddParameters(OracleCommand command, Reader reader)
    {
        command.Parameters.Add("nume", OracleDbType.Varchar2).Value = reader.LastName.Trim();
        command.Parameters.Add("prenume", OracleDbType.Varchar2).Value = reader.FirstName.Trim();
        command.Parameters.Add("email", OracleDbType.Varchar2).Value = Clean(reader.Email).DbValue();
        command.Parameters.Add("telefon", OracleDbType.Varchar2).Value = Clean(reader.Phone).DbValue();
        command.Parameters.Add("data_nasterii", OracleDbType.Date).Value = (reader.BirthDate?.Date).DbValue();
        command.Parameters.Add("data_inscriere", OracleDbType.Date).Value = reader.EnrollmentDate.Date;
        command.Parameters.Add("pk_categorie", OracleDbType.Int32).Value = reader.CategoryId;
        command.Parameters.Add("activ", OracleDbType.Char).Value = reader.IsActive ? "D" : "N";
    }

    private static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
