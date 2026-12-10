using ELibrary.App;

namespace Capturi;

/// <summary>
/// Ferestrele care se pot captura, dupa nume (primul argument al programului).
/// </summary>
static class Ferestre
{
    public static Form Creeaza(string nume) => nume switch
    {
        "principala" => new MainForm(),
        _ => throw new ArgumentException($"Fereastra necunoscuta: {nume}")
    };

    // fereastra a terminat de incarcat datele (pentru ferestrele care le citesc din baza)
    public static bool EsteGata(Form form) => true;
}
