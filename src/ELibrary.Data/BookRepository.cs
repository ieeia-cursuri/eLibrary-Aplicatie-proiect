using ELibrary.Core;
using ELibrary.Core.Models;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

namespace ELibrary.Data;

/// <summary>
/// Adaugarea cartilor: o carte noua inseamna linii in trei tabele (carti, carti_autori,
/// exemplare), scrise intr-o singura tranzactie: ori toate, ori niciuna.
/// </summary>
public class BookRepository(ConnectionFactory database)
{
    public IReadOnlyList<Publisher> GetPublishers()
    {
        using OracleConnection connection = database.Open();
        using OracleCommand command = connection.CreateCommand();
        command.CommandText = "SELECT pk_editura, denumire FROM edituri ORDER BY NLSSORT(denumire, 'NLS_SORT=ROMANIAN')";
        var publishers = new List<Publisher>();
        using OracleDataReader reader = command.ExecuteReader();
        while (reader.Read())
            publishers.Add(new Publisher(reader.GetInt("pk_editura"), reader.GetString("denumire")));
        return publishers;
    }

    public IReadOnlyList<AuthorItem> GetAuthors()
    {
        using OracleConnection connection = database.Open();
        using OracleCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT pk_autor, nume, prenume
            FROM   autori
            ORDER  BY NLSSORT(nume, 'NLS_SORT=ROMANIAN'), NLSSORT(prenume, 'NLS_SORT=ROMANIAN')
            """;
        var authors = new List<AuthorItem>();
        using OracleDataReader reader = command.ExecuteReader();
        while (reader.Read())
            authors.Add(new AuthorItem(reader.GetInt("pk_autor"), reader.GetString("nume"), reader.GetNullableString("prenume")));
        return authors;
    }

    /// <summary>
    /// Adauga cartea, autorii si exemplarele intr-o tranzactie. Daca o comanda esueaza
    /// (de exemplu un autor inexistent sau un ISBN duplicat), tranzactia se anuleaza
    /// si in baza nu ramane nimic.
    /// </summary>
    public NewBookResult Add(NewBook book)
    {
        using OracleConnection connection = database.Open();
        using OracleTransaction transaction = connection.BeginTransaction();
        try
        {
            int bookId = InsertBook(connection, book);
            InsertAuthors(connection, bookId, book.AuthorIds);
            IReadOnlyList<string> codes = InsertCopies(connection, bookId, book);

            transaction.Commit();      // abia acum modificarile devin vizibile pentru ceilalti
            return new NewBookResult(bookId, codes);
        }
        catch
        {
            transaction.Rollback();    // anuleaza tot ce s-a scris in aceasta tranzactie
            throw;                     // eroarea ajunge mai departe, neschimbata
        }
    }

    private static int InsertBook(OracleConnection connection, NewBook book)
    {
        using OracleCommand command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            INSERT INTO carti (isbn, titlu, pk_editura, pk_domeniu, an_aparitie, nr_pagini, limba)
            VALUES (:isbn, :titlu, :pk_editura, :pk_domeniu, :an_aparitie, :nr_pagini, :limba)
            RETURNING pk_carte INTO :id
            """;
        string? isbn = string.IsNullOrWhiteSpace(book.Isbn) ? null : book.Isbn.Trim().ToUpperInvariant();
        command.Parameters.Add("isbn", OracleDbType.Varchar2).Value = isbn.DbValue();
        command.Parameters.Add("titlu", OracleDbType.Varchar2).Value = book.Title.Trim();
        command.Parameters.Add("pk_editura", OracleDbType.Int32).Value = book.PublisherId.DbValue();
        command.Parameters.Add("pk_domeniu", OracleDbType.Int32).Value = book.DomainId;
        command.Parameters.Add("an_aparitie", OracleDbType.Int32).Value = book.Year.DbValue();
        command.Parameters.Add("nr_pagini", OracleDbType.Int32).Value = book.Pages.DbValue();
        command.Parameters.Add("limba", OracleDbType.Varchar2).Value = book.Language.Trim();
        OracleParameter id = command.Parameters.Add("id", OracleDbType.Int32, System.Data.ParameterDirection.Output);
        command.ExecuteNonQuery();
        return ((OracleDecimal)id.Value).ToInt32();
    }

    // legarea in tablou (array binding): o singura comanda trimisa o data, executata pentru fiecare autor
    private static void InsertAuthors(OracleConnection connection, int bookId, IReadOnlyList<int> authorIds)
    {
        using OracleCommand command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = "INSERT INTO carti_autori (pk_carte, pk_autor, ordine) VALUES (:pk_carte, :pk_autor, :ordine)";
        command.ArrayBindCount = authorIds.Count;
        command.Parameters.Add("pk_carte", OracleDbType.Int32).Value = Enumerable.Repeat(bookId, authorIds.Count).ToArray();
        command.Parameters.Add("pk_autor", OracleDbType.Int32).Value = authorIds.ToArray();
        command.Parameters.Add("ordine", OracleDbType.Int32).Value = Enumerable.Range(1, authorIds.Count).ToArray();
        command.ExecuteNonQuery();
    }

    private static IReadOnlyList<string> InsertCopies(OracleConnection connection, int bookId, NewBook book)
    {
        // codurile continua numerotarea: BIB-0057, BIB-0058... Blocam tabela pana la COMMIT,
        // ca doi bibliotecari care adauga carti in acelasi timp sa nu primeasca aceleasi coduri.
        using (OracleCommand lockTable = connection.CreateCommand())
        {
            lockTable.CommandText = "LOCK TABLE exemplare IN EXCLUSIVE MODE";
            lockTable.ExecuteNonQuery();
        }

        int last;
        using (OracleCommand max = connection.CreateCommand())
        {
            max.CommandText = """
                SELECT NVL(MAX(TO_NUMBER(SUBSTR(cod_inventar, 5))), 0)
                FROM   exemplare
                WHERE  REGEXP_LIKE(cod_inventar, '^BIB-[0-9]+$')
                """;
            last = Convert.ToInt32(max.ExecuteScalar());
        }
        IReadOnlyList<string> codes = InventoryCodes.Next(last, book.CopyCount);

        using OracleCommand command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            INSERT INTO exemplare (cod_inventar, pk_carte, data_achizitie, pret, stare, raft)
            VALUES (:cod, :pk_carte, :data_achizitie, :pret, 'NOU', :raft)
            """;
        int n = codes.Count;
        command.ArrayBindCount = n;
        command.Parameters.Add("cod", OracleDbType.Varchar2).Value = codes.ToArray();
        command.Parameters.Add("pk_carte", OracleDbType.Int32).Value = Enumerable.Repeat(bookId, n).ToArray();
        command.Parameters.Add("data_achizitie", OracleDbType.Date).Value = Enumerable.Repeat(book.AcquisitionDate.Date, n).ToArray();
        command.Parameters.Add("pret", OracleDbType.Decimal).Value =
            Enumerable.Repeat(book.Price.DbValue(), n).ToArray();
        string? shelf = string.IsNullOrWhiteSpace(book.Shelf) ? null : book.Shelf.Trim().ToUpperInvariant();
        command.Parameters.Add("raft", OracleDbType.Varchar2).Value = Enumerable.Repeat(shelf.DbValue(), n).ToArray();
        command.ExecuteNonQuery();
        return codes;
    }
}
