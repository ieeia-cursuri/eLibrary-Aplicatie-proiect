using ELibrary.Core;
using ELibrary.Core.Models;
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

    // prima linie a listei de domenii: fara filtru
    private static readonly Domain AllDomains = new(0, "(toate domeniile)", 1, null);

    public CatalogForm(ConnectionFactory database)
    {
        InitializeComponent();
        _database = database;
        _catalog = new CatalogRepository(database);
    }

    private void CatalogForm_Load(object sender, EventArgs e)
    {
        try
        {
            // lista domeniilor: prima linie inseamna "fara filtru"
            var domains = new List<Domain> { AllDomains };
            domains.AddRange(_catalog.GetDomains());
            domainComboBox.DataSource = domains;      // afiseaza Domain.ToString() = DisplayName
            LoadBooks();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    /// <summary>Citeste cartile pentru textul si domeniul alese si le afiseaza.</summary>
    private void LoadBooks()
    {
        var domain = (Domain?)domainComboBox.SelectedItem;
        int? domainId = domain is null || domain.Id == 0 ? null : domain.Id;

        Cursor = Cursors.WaitCursor;
        try
        {
            IReadOnlyList<CatalogItem> books = _catalog.Search(searchTextBox.Text, domainId);
            booksBindingSource.DataSource = books;
            summaryLabel.Text = CatalogSummary.Describe(books);
            if (books.Count == 0) copiesBindingSource.DataSource = new List<Copy>();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    // Carte noua: formular modal; dupa salvare aratam cartea in lista, cu exemplarele ei
    private void newBookButton_Click(object sender, EventArgs e)
    {
        using var form = new BookEditForm(_database);
        if (form.ShowDialog(this) != DialogResult.OK || form.Result is not NewBookResult result) return;

        searchTextBox.Text = "";
        searchTimer.Stop();               // TextChanged a pornit cronometrul: cautam acum, o singura data
        domainComboBox.SelectedIndex = 0;
        LoadBooks();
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

    private void searchTimer_Tick(object sender, EventArgs e)
    {
        searchTimer.Stop();
        LoadBooks();
    }

    private void domainComboBox_SelectionChangeCommitted(object sender, EventArgs e)
    {
        LoadBooks();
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

    // la schimbarea cartii curente, aducem exemplarele ei
    private void booksBindingSource_CurrentChanged(object sender, EventArgs e)
    {
        if (booksBindingSource.Current is not CatalogItem book)
        {
            copiesBindingSource.DataSource = new List<Copy>();
            copiesLabel.Text = "Exemplarele cărții selectate";
            return;
        }
        try
        {
            copiesBindingSource.DataSource = _catalog.GetCopies(book.BookId);
            copiesLabel.Text = $"Exemplarele cărții „{book.Title}”";
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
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
        summaryLabel.Text = "Eroare: " + DatabaseErrors.Describe(ex);
        MessageBox.Show(this, DatabaseErrors.Describe(ex), "Catalog", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
