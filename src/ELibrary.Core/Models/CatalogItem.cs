namespace ELibrary.Core.Models;

/// <summary>
/// O linie din catalog (vederea v_catalog): cartea, cu autorii si numarul de exemplare.
/// Este un model "de citire": il afisam, nu il modificam.
/// </summary>
public record CatalogItem(
    int BookId,
    string Title,
    string Authors,
    string? Publisher,
    string Domain,
    int? Year,
    string Language,
    int Copies,
    int Available);
