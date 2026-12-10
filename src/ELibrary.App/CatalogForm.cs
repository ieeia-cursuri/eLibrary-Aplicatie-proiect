using ELibrary.Core;
using ELibrary.Core.Models;
using ELibrary.Core.Security;
using ELibrary.Data;

namespace ELibrary.App;

/// <summary>
/// Catalogul: cautare dupa titlu sau autor, filtru dupa domeniu, lista cartilor
/// si exemplarele cartii selectate. Datele vin din CatalogRepository (Lucrarea 4).
/// </summary>
public partial class CatalogForm : Form
{
    private readonly ConnectionFactory _database;
    private readonly CatalogRepository _catalog;

    // o cautare noua o anuleaza pe cea in curs; la fel pentru exemplarele cartii selectate
    private readonly LatestOperation _search = new();
    private readonly LatestOperation _copies = new();

    // prima linie a listei de domenii: fara filtru
    private static readonly Domain AllDomains = new(0, "(toate domeniile)", 1, null);

    public CatalogForm(ConnectionFactory database)
    {
        InitializeComponent();
        _database = database;
        _catalog = new CatalogRepository(database);
        newBookButton.Visible = AppSession.Can(Permission.AddBooks);   // doar administratorul adauga carti
    }

    // async void: permis DOAR pentru handlerele de evenimente; tot ce urmeaza dupa await
    // ruleaza din nou pe firul ferestrei, deci putem lucra cu controalele
    private async void CatalogForm_Load(object sender, EventArgs e)
    {
        summaryLabel.Text = "Se încarcă domeniile...";
        try
        {
            // lista domeniilor: prima linie inseamna "fara filtru"
            var domains = new List<Domain> { AllDomains };
            domains.AddRange(await _catalog.GetDomainsAsync(_search.Start()));
            domainComboBox.DataSource = domains;      // afiseaza Domain.ToString() = DisplayName
        }
        catch (OperationCanceledException)
        {
            return;   // fereastra s-a inchis intre timp
        }
        catch (Exception ex)
        {
            ShowError(ex);
            return;
        }
        await LoadBooksAsync();
    }

    /// <summary>
    /// Citeste cartile pentru textul si domeniul alese si le afiseaza. Fereastra ramane
    /// utilizabila cat timp ruleaza interogarea; o cautare noua o anuleaza pe aceasta.
    /// </summary>
    private async Task LoadBooksAsync()
    {
        var domain = (Domain?)domainComboBox.SelectedItem;
        int? domainId = domain is null || domain.Id == 0 ? null : domain.Id;

        CancellationToken token = _search.Start();
        summaryLabel.Text = "Se caută...";
        Cursor = Cursors.AppStarting;   // sageata cu clepsidra: se lucreaza, dar fereastra raspunde
        try
        {
            IReadOnlyList<CatalogItem> books = await _catalog.SearchAsync(searchTextBox.Text, domainId, token);
            token.ThrowIfCancellationRequested();   // rezultatul a sosit, dar intre timp a pornit alta cautare
            booksBindingSource.DataSource = books;
            summaryLabel.Text = CatalogSummary.Describe(books);
            if (books.Count == 0) copiesBindingSource.DataSource = new List<Copy>();
        }
        catch (OperationCanceledException)
        {
            return;   // cautarea mai noua (sau inchiderea ferestrei) se ocupa de rest
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        Cursor = Cursors.Default;
    }

    // Carte noua: formular modal; dupa salvare aratam cartea in lista, cu exemplarele ei
    private async void newBookButton_Click(object sender, EventArgs e)
    {
        using var form = new BookEditForm(_database);
        if (form.ShowDialog(this) != DialogResult.OK || form.Result is not NewBookResult result) return;

        searchTextBox.Text = "";
        searchTimer.Stop();               // TextChanged a pornit cronometrul: cautam acum, o singura data
        domainComboBox.SelectedIndex = 0;
        await LoadBooksAsync();
        if (booksBindingSource.DataSource is IReadOnlyList<CatalogItem> books)
        {
            int index = books.ToList().FindIndex(b => b.BookId == result.BookId);
            if (index >= 0) booksBindingSource.Position = index;
        }
        summaryLabel.Text = $"Cartea „{form.BookTitle}” a fost adăugată, cu exemplarele {string.Join(", ", result.InventoryCodes)}.";
    }

    // fiecare litera scrisa reporneste cronometrul: cautam doar dupa o pauza de 300 ms,
    // nu dupa fiecare tasta (altfel "rebreanu" ar trimite 8 interogari)
    private void searchTextBox_TextChanged(object sender, EventArgs e)
    {
        searchTimer.Stop();
        searchTimer.Start();
    }

    private async void searchTimer_Tick(object sender, EventArgs e)
    {
        searchTimer.Stop();
        await LoadBooksAsync();
    }

    private async void domainComboBox_SelectionChangeCommitted(object sender, EventArgs e)
    {
        await LoadBooksAsync();
    }

    // Esc goleste cautarea
    private void searchTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape && searchTextBox.TextLength > 0)
        {
            searchTextBox.Clear();
            e.SuppressKeyPress = true;
        }
    }

    // la schimbarea cartii curente, aducem exemplarele ei; cu sagetile prin lista,
    // fiecare carte noua anuleaza citirea exemplarelor cartii de dinainte
    private async void booksBindingSource_CurrentChanged(object sender, EventArgs e)
    {
        CancellationToken token = _copies.Start();
        if (booksBindingSource.Current is not CatalogItem book)
        {
            copiesBindingSource.DataSource = new List<Copy>();
            copiesLabel.Text = "Exemplarele cărții selectate";
            return;
        }
        try
        {
            IReadOnlyList<Copy> copies = await _catalog.GetCopiesAsync(book.BookId, token);
            token.ThrowIfCancellationRequested();
            copiesBindingSource.DataSource = copies;
            copiesLabel.Text = $"Exemplarele cărții „{book.Title}”";
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    // la inchidere anulam ce este in curs: rezultatele nu mai au unde fi afisate
    private void CatalogForm_FormClosed(object sender, FormClosedEventArgs e)
    {
        _search.Dispose();
        _copies.Dispose();
    }

    // cartile fara exemplare disponibile apar cu gri
    private void booksGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (booksGrid.Rows[e.RowIndex].DataBoundItem is CatalogItem { Available: 0 })
        {
            e.CellStyle!.ForeColor = Color.Gray;
        }
    }

    // starea exemplarului se afiseaza in romana; exemplarele disponibile apar cu verde
    private void copiesGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (copiesGrid.Rows[e.RowIndex].DataBoundItem is not Copy copy) return;

        if (copiesGrid.Columns[e.ColumnIndex] == copyStateColumn)
        {
            e.Value = copy.State.DisplayName();
            e.FormattingApplied = true;
        }
        else if (copiesGrid.Columns[e.ColumnIndex] == copyStatusColumn)
        {
            e.CellStyle!.ForeColor = copy.IsAvailable ? Color.ForestGreen : Color.Firebrick;
        }
    }

    private void ShowError(Exception ex)
    {
        string message = AppLog.Failure(this, ex);   // scrie eroarea in jurnal si intoarce mesajul
        summaryLabel.Text = "Eroare: " + message;
        MessageBox.Show(this, message, "Catalog", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
