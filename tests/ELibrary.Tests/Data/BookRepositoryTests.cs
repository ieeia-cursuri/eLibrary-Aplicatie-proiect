using ELibrary.Core.Models;
using ELibrary.Data;
using Oracle.ManagedDataAccess.Client;

namespace ELibrary.Tests.Data;

/// <summary>
/// Testele Lucrarii 8: cartea noua se scrie in trei tabele, intr-o tranzactie.
/// Fiecare test sterge la final cartea adaugata.
/// </summary>
[Collection("Baza")]
public class BookRepositoryTests
{
    private readonly BookRepository _books = new(TestDatabase.Factory);
    private readonly CatalogRepository _catalog = new(TestDatabase.Factory);

    private static NewBook Book(string title, params int[] authorIds)
    {
        var book = new NewBook
        {
            Title = title,
            PublisherId = 6,              // Politehnium
            DomainId = 12,                // Baze de date
            Year = 2026,
            Pages = 320,
            CopyCount = 3,
            Price = 64.50m,
            Shelf = "i2",
            AcquisitionDate = new DateTime(2026, 12, 1)
        };
        book.AuthorIds.AddRange(authorIds);
        return book;
    }

    private static string UniqueTitle() => "Carte de test " + Guid.NewGuid().ToString("N")[..8];

    // sterge cartea cu titlul dat, in ordinea inversa cheilor straine
    private static void DeleteBook(string title)
    {
        const string ids = "(SELECT pk_carte FROM carti WHERE titlu = :titlu)";
        TestDatabase.Execute($"DELETE FROM exemplare WHERE pk_carte IN {ids}", ("titlu", title));
        TestDatabase.Execute($"DELETE FROM carti_autori WHERE pk_carte IN {ids}", ("titlu", title));
        TestDatabase.Execute("DELETE FROM carti WHERE titlu = :titlu", ("titlu", title));
    }

    private async Task<int> CountTitle(string title) => (await _catalog.SearchAsync(null)).Count(b => b.Title == title);

    [DbFact]
    public void GetPublishersAndAuthors_ReadTheLists()
    {
        Assert.Equal(11, _books.GetPublishers().Count);
        var authors = _books.GetAuthors();
        Assert.Equal(32, authors.Count);
        Assert.Equal("Asimov Isaac", authors[0].FullName);
    }

    [DbFact]
    public async Task Add_WritesTheBookAuthorsAndCopies()
    {
        string title = UniqueTitle();
        try
        {
            NewBookResult result = _books.Add(Book(title, 29, 30));   // Dan Popa, Mihaela Ionescu

            // codurile continua dupa BIB-0056, ultimul din datele initiale
            Assert.Equal(["BIB-0057", "BIB-0058", "BIB-0059"], result.InventoryCodes);

            CatalogItem item = Assert.Single(await _catalog.SearchAsync(title));
            Assert.Equal(result.BookId, item.BookId);
            Assert.Equal("Dan Popa, Mihaela Ionescu", item.Authors);   // in ordinea aleasa
            Assert.Equal("Baze de date", item.Domain);
            Assert.Equal(3, item.Available);

            var copies = await _catalog.GetCopiesAsync(result.BookId);
            Assert.All(copies, c =>
            {
                Assert.Equal(CopyState.New, c.State);
                Assert.Equal(64.50m, c.Price);
                Assert.Equal("I2", c.Shelf);
            });
        }
        finally
        {
            DeleteBook(title);
        }
    }

    [DbFact]
    public async Task Add_MissingAuthor_RollsBackEverything()
    {
        string title = UniqueTitle();
        try
        {
            // al doilea autor nu exista: INSERT-ul in carti_autori esueaza (ORA-02291),
            // dupa ce cartea fusese deja scrisa in tabela carti
            var ex = Assert.Throws<OracleException>(() => _books.Add(Book(title, 29, 999)));

            Assert.Equal(24381, ex.Number);                       // ORA-24381: error(s) in array DML
            Assert.Equal(2291, DatabaseErrors.OracleCode(ex));     // eroarea liniei 2 din tablou
            Assert.Equal("Unul dintre autorii aleși nu există.", DatabaseErrors.Describe(ex));
            Assert.Equal(0, await CountTitle(title));   // ROLLBACK: nici cartea nu a ramas
        }
        finally
        {
            DeleteBook(title);
        }
    }

    [DbFact]
    public async Task Add_DuplicateIsbn_IsRejected()
    {
        string title = UniqueTitle();
        try
        {
            var book = Book(title, 29);
            book.Isbn = "978-0-2073-9651-9";   // ISBN-ul cartii "Baze de date relationale. Culegere de probleme"

            var ex = Assert.Throws<OracleException>(() => _books.Add(book));

            Assert.Equal("Există deja o carte cu acest ISBN.", DatabaseErrors.Describe(ex));
            Assert.Equal(0, await CountTitle(title));
        }
        finally
        {
            DeleteBook(title);
        }
    }
}
