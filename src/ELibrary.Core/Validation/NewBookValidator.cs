using System.Text.RegularExpressions;
using ELibrary.Core.Models;

namespace ELibrary.Core.Validation;

/// <summary>
/// Regulile pentru o carte noua, verificate inainte de salvare. Limitele sunt cele din
/// tabela carti (titlu de cel mult 200 de caractere, an intre 1450 si 2100, pagini > 0)
/// si din carti_autori (cel mult 20 de autori).
/// </summary>
public static partial class NewBookValidator
{
    // ISBN-10 sau ISBN-13, cu sau fara cratime: 978-0-07-352332-3, 0131103628
    [GeneratedRegex(@"^(97[89])?\d{9}[\dX]$")]
    private static partial Regex IsbnDigits();

    public const int MaxCopies = 20;

    public static IReadOnlyList<ValidationError> Validate(NewBook book, DateTime today)
    {
        var errors = new List<ValidationError>();

        if (string.IsNullOrWhiteSpace(book.Title))
            errors.Add(new(nameof(NewBook.Title), "Titlul este obligatoriu."));
        else if (book.Title.Trim().Length > 200)
            errors.Add(new(nameof(NewBook.Title), "Titlul are cel mult 200 de caractere."));

        if (!string.IsNullOrWhiteSpace(book.Isbn) &&
            !IsbnDigits().IsMatch(book.Isbn.Replace("-", "").Replace(" ", "").ToUpperInvariant()))
            errors.Add(new(nameof(NewBook.Isbn), "ISBN-ul are 10 sau 13 cifre (cratimele sunt permise)."));

        if (book.DomainId <= 0)
            errors.Add(new(nameof(NewBook.DomainId), "Alegeți domeniul."));

        if (book.Year is int year && (year < 1450 || year > today.Year + 1))
            errors.Add(new(nameof(NewBook.Year), $"Anul apariției este între 1450 și {today.Year + 1}."));

        if (book.Pages is int pages && pages <= 0)
            errors.Add(new(nameof(NewBook.Pages), "Numărul de pagini este pozitiv."));

        if (string.IsNullOrWhiteSpace(book.Language))
            errors.Add(new(nameof(NewBook.Language), "Limba este obligatorie."));

        if (book.AuthorIds.Count == 0)
            errors.Add(new(nameof(NewBook.AuthorIds), "Alegeți cel puțin un autor."));
        else if (book.AuthorIds.Count > 20)
            errors.Add(new(nameof(NewBook.AuthorIds), "O carte are cel mult 20 de autori."));
        else if (book.AuthorIds.Distinct().Count() != book.AuthorIds.Count)
            errors.Add(new(nameof(NewBook.AuthorIds), "Un autor apare de două ori."));

        if (book.CopyCount < 1 || book.CopyCount > MaxCopies)
            errors.Add(new(nameof(NewBook.CopyCount), $"Numărul de exemplare este între 1 și {MaxCopies}."));

        if (book.Price is < 0)
            errors.Add(new(nameof(NewBook.Price), "Prețul nu poate fi negativ."));

        return errors;
    }
}
