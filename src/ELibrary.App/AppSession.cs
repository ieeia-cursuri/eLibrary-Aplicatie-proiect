namespace ELibrary.App;

/// <summary>
/// Datele sesiunii de lucru. Pana la autentificare (Lucrarea 12), toate operatiile
/// se inregistreaza pe numele bibliotecarului 1 din tabela bibliotecari (Avram Laura).
/// </summary>
public static class AppSession
{
    public static int LibrarianId { get; set; } = 1;
    public static string LibrarianName { get; set; } = "Avram Laura";
}
