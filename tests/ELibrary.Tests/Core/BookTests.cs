using ELibrary.Core.Models;

namespace ELibrary.Tests.Core;

/// <summary>Cartea: titlul, autorii si exemplarele disponibile.</summary>
public class BookTests
{
    [Fact]
    public void Title_IsTrimmed()
    {
        var book = new Book { Title = "  Ion  " };
        Assert.Equal("Ion", book.Title);
    }

    [Fact]
    public void AuthorNames_KeepsTheCoverOrder()
    {
        var book = new Book { Title = "Database System Concepts" };
        book.Authors.Add(new Author { LastName = "Silberschatz", FirstName = "Abraham" });
        book.Authors.Add(new Author { LastName = "Korth", FirstName = "Henry F." });

        Assert.Equal("Abraham Silberschatz, Henry F. Korth", book.AuthorNames);
    }

    [Fact]
    public void AvailableCopies_CountsOnlyLendableCopiesNotOnLoan()
    {
        var book = new Book { Title = "Ion" };
        book.Copies.Add(new Copy { InventoryCode = "BIB-0001", State = CopyState.Good, IsOnLoan = true });
        book.Copies.Add(new Copy { InventoryCode = "BIB-0002", State = CopyState.Good });
        book.Copies.Add(new Copy { InventoryCode = "BIB-0003", State = CopyState.Damaged });
        book.Copies.Add(new Copy { InventoryCode = "BIB-0004", State = CopyState.Worn });

        Assert.Equal(2, book.AvailableCopies);   // BIB-0002 si BIB-0004
    }

    [Theory]
    [InlineData(1920, "Ion (1920)")]
    [InlineData(null, "Ion")]
    public void ToString_ShowsTheYearWhenKnown(int? year, string expected)
    {
        Assert.Equal(expected, new Book { Title = "Ion", Year = year }.ToString());
    }

    [Theory]
    [InlineData(1885, 1944, "1885–1944")]
    [InlineData(1937, null, "n. 1937")]
    [InlineData(null, null, "")]
    public void Author_LifeSpan(int? born, int? died, string expected)
    {
        var author = new Author { LastName = "X", BirthYear = born, DeathYear = died };
        Assert.Equal(expected, author.LifeSpan);
    }
}
