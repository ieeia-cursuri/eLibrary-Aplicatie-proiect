using ELibrary.Core;
using ELibrary.Core.Models;

namespace ELibrary.Tests.Core;

/// <summary>Textele afisate in catalog: acordul cu numeralul, rezumatul, situatia exemplarului.</summary>
public class CatalogSummaryTests
{
    // in romana: "1 carte", "2 cărți", "19 cărți", dar "20 de cărți", "101 cărți", "120 de cărți"
    [Theory]
    [InlineData(0, "0 de cărți")]
    [InlineData(1, "1 carte")]
    [InlineData(2, "2 cărți")]
    [InlineData(19, "19 cărți")]
    [InlineData(20, "20 de cărți")]
    [InlineData(29, "29 de cărți")]
    [InlineData(100, "100 de cărți")]
    [InlineData(101, "101 cărți")]
    [InlineData(119, "119 cărți")]
    [InlineData(120, "120 de cărți")]
    public void Count_UsesDeFromTwenty(int n, string expected)
    {
        Assert.Equal(expected, RomanianText.Count(n, "carte", "cărți"));
    }

    [Fact]
    public void Describe_EmptyList_SaysNothingFound()
    {
        Assert.Equal("Nicio carte nu corespunde căutării.", CatalogSummary.Describe([]));
    }

    [Fact]
    public void Describe_SumsAvailableCopies()
    {
        // Arrange: doua carti, cu 1 si 0 exemplare disponibile
        CatalogItem[] items =
        [
            new(1, "Ion", "Liviu Rebreanu", "Polirom", "Roman", 1920, "ro", 3, 1),
            new(2, "Dune", "Frank Herbert", "Nemira", "Științifico-fantastic", 1965, "ro", 1, 0),
        ];

        // Act
        string text = CatalogSummary.Describe(items);

        // Assert
        Assert.Equal("2 cărți, 1 exemplar disponibil", text);
    }

    [Theory]
    [InlineData(CopyState.Good, false, "disponibil")]
    [InlineData(CopyState.Worn, false, "disponibil")]
    [InlineData(CopyState.Good, true, "împrumutat")]
    [InlineData(CopyState.Discarded, false, "indisponibil (casat)")]
    public void Copy_StatusText(CopyState state, bool onLoan, string expected)
    {
        var copy = new Copy { InventoryCode = "BIB-0001", State = state, IsOnLoan = onLoan };
        Assert.Equal(expected, copy.StatusText);
    }
}
