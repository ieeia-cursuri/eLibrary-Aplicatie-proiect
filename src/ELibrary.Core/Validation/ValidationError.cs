namespace ELibrary.Core.Validation;

/// <summary>
/// O greseala gasita la validare: campul (numele proprietatii) si mesajul pentru utilizator.
/// Un "record" este o clasa cu egalitate dupa valori: doua erori cu acelasi camp
/// si acelasi mesaj sunt egale.
/// </summary>
public record ValidationError(string Field, string Message);
