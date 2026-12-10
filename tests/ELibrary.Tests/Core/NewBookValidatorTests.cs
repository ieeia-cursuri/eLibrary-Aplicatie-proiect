using ELibrary.Core;
using ELibrary.Core.Models;
using ELibrary.Core.Validation;

namespace ELibrary.Tests.Core;

/// <summary>Regulile cartii noi si codurile de inventar (Lucrarea 8).</summary>
public class NewBookValidatorTests
{
    private static readonly DateTime Today = new(2026, 12, 10);

    private static NewBook ValidBook()
    {
        var book = new NewBook { Title = "Sisteme de gestiune a bazelor de date", DomainId = 12, Year = 2026, CopyCount = 2 };
        book.AuthorIds.Add(29);
        return book;
    }

    private static List<string> Fields(NewBook book) =>
        NewBookValidator.Validate(book, Today).Select(e => e.Field).ToList();

    [Fact]
    public void ValidBook_HasNoErrors()
    {
        Assert.Empty(NewBookValidator.Validate(ValidBook(), Today));
    }

    [Fact]
    public void EmptyBook_ReportsEveryRequiredField()
    {
        var book = new NewBook { CopyCount = 0, Language = " " };
        Assert.Equal(["Title", "DomainId", "Language", "AuthorIds", "CopyCount"], Fields(book));
    }

    [Theory]
    [InlineData(1449, true)]
    [InlineData(1450, false)]
    [InlineData(2027, false)]   // anul viitor: cartea poate fi comandata inainte de aparitie
    [InlineData(2028, true)]
    public void Year_Limits(int year, bool hasError)
    {
        var book = ValidBook();
        book.Year = year;
        Assert.Equal(hasError, Fields(book).Contains("Year"));
    }

    [Theory]
    [InlineData("978-0-07-352332-3", false)]
    [InlineData("0131103628", false)]
    [InlineData("0-13-110362-X", false)]
    [InlineData("978-0-07", true)]
    [InlineData("ISBN 978", true)]
    public void Isbn_Format(string isbn, bool hasError)
    {
        var book = ValidBook();
        book.Isbn = isbn;
        Assert.Equal(hasError, Fields(book).Contains("Isbn"));
    }

    [Fact]
    public void SameAuthorTwice_IsAnError()
    {
        var book = ValidBook();
        book.AuthorIds.Add(29);
        Assert.Equal("Un autor apare de două ori.", NewBookValidator.Validate(book, Today).Single().Message);
    }

    [Fact]
    public void InventoryCodes_ContinueFromTheLastNumber()
    {
        Assert.Equal(["BIB-0057", "BIB-0058", "BIB-0059"], InventoryCodes.Next(56, 3));
        Assert.Equal("BIB-10000", InventoryCodes.Format(10000));
    }
}
