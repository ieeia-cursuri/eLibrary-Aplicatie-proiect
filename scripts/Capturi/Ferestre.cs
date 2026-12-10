using ELibrary.App;
using ELibrary.Data;

namespace Capturi;

/// <summary>
/// Ferestrele care se pot captura, dupa nume (primul argument al programului).
/// Datele vin din baza de test (variabila ELIB_ConnectionStrings__Biblioteca,
/// implicit containerul elib-app-test de pe portul 1524).
/// </summary>
static class Ferestre
{
    static readonly string Conexiune =
        Environment.GetEnvironmentVariable("ELIB_ConnectionStrings__Biblioteca")
        ?? "User Id=bib_6403_1;Password=Bib6403_1;Data Source=localhost:1524/XEPDB1";

    static ConnectionFactory Baza => new(Conexiune);

    public static Form Creeaza(string nume) => nume switch
    {
        "principala" => new MainForm(Baza),
        "conexiune" => new ConnectionInfoForm(Baza),
        "conexiune-esuata" => new ConnectionInfoForm(new ConnectionFactory(
            "User Id=bib_6403_1;Password=Bib6403_1;Data Source=localhost:1599/XEPDB1")),
        _ => throw new ArgumentException($"Fereastra necunoscuta: {nume}")
    };

    // cat asteptam dupa afisare, ca fereastra sa-si citeasca datele
    public static bool EsteGata(Form form, TimeSpan trecut) => trecut > TimeSpan.FromSeconds(3);
}
