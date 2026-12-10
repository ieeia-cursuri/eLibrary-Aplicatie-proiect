using ELibrary.Core.Security;

namespace ELibrary.App;

/// <summary>
/// Sesiunea de lucru: utilizatorul autentificat la pornire (Lucrarea 12). Operatiile se
/// inregistreaza pe numele bibliotecarului caruia ii apartine contul.
/// </summary>
public static class AppSession
{
    public static SignedInUser? User { get; private set; }

    public static void SignIn(SignedInUser user) => User = user;

    private static SignedInUser Current =>
        User ?? throw new InvalidOperationException("Niciun utilizator autentificat.");

    public static int LibrarianId => Current.LibrarianId;
    public static string LibrarianName => Current.FullName;

    /// <summary>Are utilizatorul permisiunea? Fara utilizator autentificat: nu.</summary>
    public static bool Can(Permission permission) => User?.Can(permission) ?? false;
}
