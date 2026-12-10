using ELibrary.Core;
using ELibrary.Core.Models;

namespace ELibrary.Tests.Core;

/// <summary>Normalizarea textului cautat si afisarea domeniilor.</summary>
public class SearchTextTests
{
    [Theory]
    [InlineData("  Moromeții ", "MOROMETII")]
    [InlineData("Pădurea spânzuraților", "PADUREA SPANZURATILOR")]
    [InlineData("Ştefan", "STEFAN")]                // s cu sedila (vechea grafie)
    [InlineData("Saint-Exupéry", "SAINT-EXUPERY")]
    [InlineData("C++", "C++")]
    public void Normalize_RemovesDiacriticsAndUppercases(string text, string expected)
    {
        Assert.Equal(expected, SearchText.Normalize(text));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Normalize_EmptyText_IsNull(string? text)
    {
        Assert.Null(SearchText.Normalize(text));
    }

    [Theory]
    [InlineData(1, "Tehnică")]
    [InlineData(2, "    Informatică")]
    [InlineData(3, "        Baze de date")]
    public void Domain_DisplayName_IsIndentedByLevel(int level, string expected)
    {
        var domain = new Domain(1, expected.Trim(), level, null);
        Assert.Equal(expected, domain.DisplayName);
    }
}
