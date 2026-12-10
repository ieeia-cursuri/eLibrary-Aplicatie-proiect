using ELibrary.Core.Models;
using ELibrary.Core.Validation;

namespace ELibrary.Tests.Core;

/// <summary>Regulile de validare ale unui cititor.</summary>
public class ReaderValidatorTests
{
    private static readonly DateTime Today = new(2026, 12, 10);

    // un cititor corect, pe care fiecare test il "strica" intr-un singur loc
    private static Reader ValidReader() => new()
    {
        LastName = "Popescu",
        FirstName = "Andrei",
        Email = "andrei.popescu@exemplu.ro",
        Phone = "0722 111 222",
        BirthDate = new DateTime(2004, 5, 17),
        CategoryId = 1
    };

    [Fact]
    public void ValidReader_HasNoErrors()
    {
        Assert.Empty(ReaderValidator.Validate(ValidReader(), Today));
    }

    [Fact]
    public void EmptyNames_AreRejected()
    {
        // Arrange
        var reader = ValidReader();
        reader.LastName = "  ";
        reader.FirstName = "";

        // Act
        var errors = ReaderValidator.Validate(reader, Today);

        // Assert
        Assert.Equal(
            [new ValidationError("LastName", "Numele este obligatoriu."),
             new ValidationError("FirstName", "Prenumele este obligatoriu.")],
            errors);
    }

    [Theory]
    [InlineData("ana@exemplu.ro", true)]
    [InlineData("ana.maria@student.tuiasi.ro", true)]
    [InlineData("ana@exemplu", false)]
    [InlineData("ana exemplu.ro", false)]
    [InlineData("@exemplu.ro", false)]
    [InlineData("ana@@exemplu.ro", false)]
    public void Email_MustLookLikeAnAddress(string email, bool valid)
    {
        var reader = ValidReader();
        reader.Email = email;

        var errors = ReaderValidator.Validate(reader, Today);

        Assert.Equal(valid, !errors.Any(e => e.Field == nameof(Reader.Email)));
    }

    [Fact]
    public void Email_IsOptional()
    {
        var reader = ValidReader();
        reader.Email = null;
        Assert.Empty(ReaderValidator.Validate(reader, Today));
    }

    [Theory]
    [InlineData("0722111222", true)]
    [InlineData("+40 722 111 222", true)]
    [InlineData("0722-111-222", false)]
    [InlineData("123", false)]
    public void Phone_Format(string phone, bool valid)
    {
        var reader = ValidReader();
        reader.Phone = phone;

        var errors = ReaderValidator.Validate(reader, Today);

        Assert.Equal(valid, !errors.Any(e => e.Field == nameof(Reader.Phone)));
    }

    [Fact]
    public void BirthDate_InTheFuture_IsRejected()
    {
        var reader = ValidReader();
        reader.BirthDate = Today.AddDays(1);

        var error = Assert.Single(ReaderValidator.Validate(reader, Today));
        Assert.Equal(nameof(Reader.BirthDate), error.Field);
    }

    [Fact]
    public void Category_IsRequired()
    {
        var reader = ValidReader();
        reader.CategoryId = 0;

        var error = Assert.Single(ReaderValidator.Validate(reader, Today));
        Assert.Equal("Alegeți categoria cititorului.", error.Message);
    }

    [Fact]
    public void LongNames_AreRejected()
    {
        var reader = ValidReader();
        reader.LastName = new string('x', 51);

        var error = Assert.Single(ReaderValidator.Validate(reader, Today));
        Assert.Equal(nameof(Reader.LastName), error.Field);
    }

    [Theory]
    [InlineData("2004-05-17", 22)]   // si-a serbat ziua in 2026
    [InlineData("2004-12-11", 21)]   // ziua de nastere este maine
    [InlineData("2004-12-10", 22)]   // azi
    public void AgeOn_CountsFullYears(string birth, int expected)
    {
        var reader = ValidReader();
        reader.BirthDate = DateTime.Parse(birth);
        Assert.Equal(expected, reader.AgeOn(Today));
    }
}
