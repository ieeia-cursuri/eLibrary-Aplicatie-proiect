namespace ELibrary.Core.Models;

/// <summary>
/// O linie din lista cititorilor: datele afisate, cu numele categoriei.
/// Pentru modificare citim cititorul intreg (Reader), dupa Id.
/// </summary>
public record ReaderRow(
    int Id,
    string LastName,
    string FirstName,
    string Category,
    string? Email,
    string? Phone,
    DateTime EnrollmentDate,
    bool IsActive)
{
    public string FullName => $"{LastName} {FirstName}";
}
