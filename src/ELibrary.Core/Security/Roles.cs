namespace ELibrary.Core.Security;

/// <summary>Rolul unui utilizator al aplicatiei (coloana utilizatori.rol).</summary>
public enum UserRole
{
    Librarian,       // BIBLIOTECAR
    Administrator    // ADMINISTRATOR
}

/// <summary>Ce poate face un utilizator. Ferestrele intreaba de permisiuni, nu de roluri.</summary>
public enum Permission
{
    AddBooks,        // carte noua in catalog
    DeleteReaders,   // stergerea unui cititor
    ViewReports      // fereastra Rapoarte
}

public static class Roles
{
    /// <summary>Rolul dupa codul din baza de date.</summary>
    public static UserRole FromCode(string code) => code switch
    {
        "BIBLIOTECAR" => UserRole.Librarian,
        "ADMINISTRATOR" => UserRole.Administrator,
        _ => throw new ArgumentException($"Rol necunoscut: {code}", nameof(code))
    };

    public static string DisplayName(this UserRole role) => role switch
    {
        UserRole.Librarian => "bibliotecar",
        UserRole.Administrator => "administrator",
        _ => role.ToString()
    };

    /// <summary>
    /// Tabelul permisiunilor, intr-un singur loc. Bibliotecarul lucreaza cu cititorii si
    /// imprumuturile (nu are nevoie de permisiuni in plus); administratorul poate, in plus,
    /// sa adauge carti, sa stearga cititori si sa vada rapoartele.
    /// </summary>
    private static readonly Dictionary<UserRole, Permission[]> Granted = new()
    {
        [UserRole.Librarian] = [],
        [UserRole.Administrator] = [Permission.AddBooks, Permission.DeleteReaders, Permission.ViewReports],
    };

    public static bool Allows(this UserRole role, Permission permission) =>
        Granted.TryGetValue(role, out Permission[]? granted) && granted.Contains(permission);
}

/// <summary>Utilizatorul autentificat: contul si bibliotecarul pe numele caruia lucreaza.</summary>
public record SignedInUser(int Id, string UserName, int LibrarianId, string FullName, UserRole Role)
{
    public bool Can(Permission permission) => Role.Allows(permission);
}
