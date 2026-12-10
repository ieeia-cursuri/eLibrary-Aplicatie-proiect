using System.Reflection;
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

    /// <summary>
    /// Fereastra si, optional, ce facem in ea dupa incarcare (scriem in campuri,
    /// alegem un rand), ca un utilizator, inainte de captura.
    /// </summary>
    public static (Form Form, Action<Form>? Actiune) Creeaza(string nume) => nume switch
    {
        "principala" => (new MainForm(Baza), null),
        "conexiune" => (new ConnectionInfoForm(Baza), null),
        "conexiune-esuata" => (new ConnectionInfoForm(new ConnectionFactory(
            "User Id=bib_6403_1;Password=Bib6403_1;Data Source=localhost:1599/XEPDB1")), null),
        "catalog" => (new CatalogForm(Baza), f => SelecteazaRand(f, "booksGrid", "Ion")),
        "catalog-cautare" => (new CatalogForm(Baza), f =>
        {
            Gaseste<TextBox>(f, "searchTextBox").Text = "rebreanu";
            Asteapta(1500);   // cautarea porneste dupa 300 ms de pauza
            SelecteazaRand(f, "booksGrid", "Ion");
        }),
        "catalog-domeniu" => (new CatalogForm(Baza), f =>
        {
            var combo = Gaseste<ComboBox>(f, "domainComboBox");
            combo.SelectedIndex = combo.FindStringExact("    Informatică");
            Apeleaza(f, "domainComboBox_SelectionChangeCommitted");   // ca la alegerea cu mouse-ul
            Asteapta(1500);
        }),
        "cititori" => (new ReadersForm(Baza), f =>
        {
            Gaseste<CheckBox>(f, "showInactiveCheckBox").Checked = true;
            Asteapta(1000);
            SelecteazaRand(f, "readersGrid", "Ionescu");
        }),
        "cititor-modificare" => (new ReaderEditForm(new ReaderRepository(Baza), new ReaderRepository(Baza).GetById(1)), null),
        "cititor-erori" => (new ReaderEditForm(new ReaderRepository(Baza)), f =>
        {
            Gaseste<TextBox>(f, "lastNameTextBox").Text = "Vasilescu";
            Gaseste<TextBox>(f, "emailTextBox").Text = "vasilescu@exemplu";
            Gaseste<TextBox>(f, "phoneTextBox").Text = "0740-111-222";
            Gaseste<Button>(f, "saveButton").PerformClick();
            Asteapta(500);
        }),
        "cititor-email-duplicat" => (new ReaderEditForm(new ReaderRepository(Baza)), f =>
        {
            Gaseste<TextBox>(f, "lastNameTextBox").Text = "Vasilescu";
            Gaseste<TextBox>(f, "firstNameTextBox").Text = "Andrei";
            Gaseste<TextBox>(f, "emailTextBox").Text = "andrei.popescu@exemplu.ro";
            var categorie = Gaseste<ComboBox>(f, "categoryComboBox");
            categorie.SelectedIndex = 0;
            Gaseste<Button>(f, "saveButton").PerformClick();
            Asteapta(1000);
        }),
        "imprumuturi" => (new LoansForm(Baza), null),
        "imprumuturi-prelungire" => (new LoansForm(Baza), f =>
        {
            SelecteazaRand(f, "loansGrid", "Popescu Andrei");
            Gaseste<Button>(f, "extendButton").PerformClick();
            Asteapta(800);
        }),
        "imprumut-nou" => (new LendForm(Baza), f => AlegeCititor(f, "BIB-0007", "Zaharia Paul", false)),
        "imprumut-refuzat" => (new LendForm(Baza), f => AlegeCititor(f, "BIB-0002", "Rusu Alexandru", true)),
        _ => throw new ArgumentException($"Fereastra necunoscuta: {nume}")
    };

    // cat asteptam dupa afisare, ca fereastra sa-si citeasca datele
    public static bool EsteGata(Form form, TimeSpan trecut) => trecut > TimeSpan.FromSeconds(3);

    public static T Gaseste<T>(Form form, string nume) where T : Control =>
        (T)(form.Controls.Find(nume, true).FirstOrDefault()
            ?? throw new ArgumentException($"Controlul {nume} nu exista in {form.Name}"));

    /// <summary>Formularul de imprumut: codul, cititorul ales (ca din lista) si, optional, clic pe Imprumuta.</summary>
    static void AlegeCititor(Form form, string cod, string cititor, bool imprumuta)
    {
        Gaseste<TextBox>(form, "codeTextBox").Text = cod;
        var combo = Gaseste<ComboBox>(form, "readerComboBox");
        combo.SelectedIndex = combo.FindStringExact(cititor);
        Apeleaza(form, "readerComboBox_SelectionChangeCommitted");
        Asteapta(800);
        if (imprumuta)
        {
            Gaseste<Button>(form, "lendButton").PerformClick();
            Asteapta(800);
        }
    }

    /// <summary>Selecteaza primul rand al grilei care are textul dat in prima coloana.</summary>
    static void SelecteazaRand(Form form, string grila, string text)
    {
        var grid = Gaseste<DataGridView>(form, grila);
        foreach (DataGridViewRow row in grid.Rows)
        {
            if (Equals(row.Cells[0].Value, text))
            {
                grid.CurrentCell = row.Cells[0];
                Asteapta(800);
                return;
            }
        }
        throw new ArgumentException($"Randul '{text}' nu exista in {grila}");
    }

    /// <summary>Apeleaza un handler de eveniment privat al formularului (doar pentru capturi).</summary>
    static void Apeleaza(Form form, string metoda)
    {
        var m = form.GetType().GetMethod(metoda, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new ArgumentException($"Metoda {metoda} nu exista");
        m.Invoke(form, [form, EventArgs.Empty]);
    }

    public static void Asteapta(int ms)
    {
        var start = DateTime.Now;
        while ((DateTime.Now - start).TotalMilliseconds < ms)
        {
            Application.DoEvents();
            Thread.Sleep(25);
        }
    }
}
