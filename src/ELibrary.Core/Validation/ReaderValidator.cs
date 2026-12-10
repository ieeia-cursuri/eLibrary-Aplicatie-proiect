using System.Text.RegularExpressions;
using ELibrary.Core.Models;

namespace ELibrary.Core.Validation;

/// <summary>
/// Regulile pentru datele unui cititor, verificate in aplicatie inainte de salvare.
/// Aceleasi limite ca in tabela cititori (lungimea coloanelor, NOT NULL), plus
/// reguli de format pe care baza nu le verifica (e-mail, telefon).
/// </summary>
public static partial class ReaderValidator
{
    // expresie regulata generata la compilare (atributul GeneratedRegex)
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailPattern();

    [GeneratedRegex(@"^\+?[0-9 ]{6,20}$")]
    private static partial Regex PhonePattern();

    public static IReadOnlyList<ValidationError> Validate(Reader reader, DateTime today)
    {
        var errors = new List<ValidationError>();

        if (string.IsNullOrWhiteSpace(reader.LastName))
            errors.Add(new(nameof(Reader.LastName), "Numele este obligatoriu."));
        else if (reader.LastName.Trim().Length > 50)
            errors.Add(new(nameof(Reader.LastName), "Numele are cel mult 50 de caractere."));

        if (string.IsNullOrWhiteSpace(reader.FirstName))
            errors.Add(new(nameof(Reader.FirstName), "Prenumele este obligatoriu."));
        else if (reader.FirstName.Trim().Length > 50)
            errors.Add(new(nameof(Reader.FirstName), "Prenumele are cel mult 50 de caractere."));

        if (!string.IsNullOrWhiteSpace(reader.Email))
        {
            string email = reader.Email.Trim();
            if (email.Length > 100)
                errors.Add(new(nameof(Reader.Email), "Adresa de e-mail are cel mult 100 de caractere."));
            else if (!EmailPattern().IsMatch(email))
                errors.Add(new(nameof(Reader.Email), "Adresa de e-mail nu are forma nume@domeniu.ro."));
        }

        if (!string.IsNullOrWhiteSpace(reader.Phone) && !PhonePattern().IsMatch(reader.Phone.Trim()))
            errors.Add(new(nameof(Reader.Phone), "Telefonul conține doar cifre și spații (6–20), eventual cu + la început."));

        if (reader.BirthDate is DateTime birth)
        {
            if (birth.Date > today.Date)
                errors.Add(new(nameof(Reader.BirthDate), "Data nașterii nu poate fi în viitor."));
            else if (birth.Year < 1900)
                errors.Add(new(nameof(Reader.BirthDate), "Data nașterii este prea veche."));
        }

        if (reader.CategoryId <= 0)
            errors.Add(new(nameof(Reader.CategoryId), "Alegeți categoria cititorului."));

        return errors;
    }
}
