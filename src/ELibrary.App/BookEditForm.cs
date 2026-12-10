using System.ComponentModel;
using ELibrary.Core.Models;
using ELibrary.Core.Validation;
using ELibrary.Data;

namespace ELibrary.App;

/// <summary>
/// Formularul modal pentru o carte noua: datele cartii, autorii in ordinea de pe coperta
/// si exemplarele cumparate. Salvarea scrie in trei tabele, intr-o tranzactie (BookRepository.Add).
/// </summary>
public partial class BookEditForm : Form
{
    private readonly BookRepository _books;
    private readonly CatalogRepository _catalog;

    // autorii cartii: BindingList anunta lista legata (ListBox) la fiecare adaugare, stergere sau mutare
    private readonly BindingList<AuthorItem> _selectedAuthors = [];

    private readonly Dictionary<string, Control> _fields;

    public BookEditForm(ConnectionFactory database)
    {
        InitializeComponent();
        _books = new BookRepository(database);
        _catalog = new CatalogRepository(database);
        _fields = new()
        {
            [nameof(NewBook.Title)] = titleTextBox,
            [nameof(NewBook.Isbn)] = isbnTextBox,
            [nameof(NewBook.DomainId)] = domainComboBox,
            [nameof(NewBook.Year)] = yearTextBox,
            [nameof(NewBook.Pages)] = pagesTextBox,
            [nameof(NewBook.Language)] = languageComboBox,
            [nameof(NewBook.AuthorIds)] = selectedListBox,
            [nameof(NewBook.CopyCount)] = copiesNumeric,
            [nameof(NewBook.Price)] = priceNumeric,
        };
    }

    /// <summary>Cartea salvata: cheia si codurile exemplarelor (dupa OK).</summary>
    public NewBookResult? Result { get; private set; }

    /// <summary>Titlul cartii salvate.</summary>
    public string BookTitle => titleTextBox.Text.Trim();

    private async void BookEditForm_Load(object sender, EventArgs e)
    {
        try
        {
            var publishers = new List<Publisher> { new(0, "(fără editură)") };
            publishers.AddRange(_books.GetPublishers());
            publisherComboBox.DataSource = publishers;

            domainComboBox.DataSource = await _catalog.GetDomainsAsync();
            domainComboBox.SelectedIndex = -1;   // domeniul trebuie ales

            availableListBox.DataSource = _books.GetAuthors();
            selectedListBox.DataSource = _selectedAuthors;
        }
        catch (Exception ex)
        {
            errorsLabel.Text = AppLog.Failure(this, ex);
            saveButton.Enabled = false;
        }
    }

    // ---- autorii: adaugare, scoatere, ordine ----

    private void addAuthorButton_Click(object sender, EventArgs e)
    {
        if (availableListBox.SelectedItem is AuthorItem author && !_selectedAuthors.Contains(author))
        {
            _selectedAuthors.Add(author);
            selectedListBox.SelectedItem = author;
        }
    }

    private void availableListBox_DoubleClick(object sender, EventArgs e) => addAuthorButton.PerformClick();

    private void removeAuthorButton_Click(object sender, EventArgs e)
    {
        if (selectedListBox.SelectedItem is AuthorItem author) _selectedAuthors.Remove(author);
    }

    private void upButton_Click(object sender, EventArgs e) => MoveSelectedAuthor(-1);

    private void downButton_Click(object sender, EventArgs e) => MoveSelectedAuthor(+1);

    private void MoveSelectedAuthor(int step)
    {
        int index = selectedListBox.SelectedIndex;
        int target = index + step;
        if (index < 0 || target < 0 || target >= _selectedAuthors.Count) return;
        AuthorItem author = _selectedAuthors[index];
        _selectedAuthors.RemoveAt(index);
        _selectedAuthors.Insert(target, author);
        selectedListBox.SelectedIndex = target;
    }

    // ---- salvarea ----

    /// <summary>Citeste controalele; textele care nu sunt numere devin erori, nu exceptii.</summary>
    private NewBook ReadFields(List<ValidationError> errors)
    {
        var book = new NewBook
        {
            Title = titleTextBox.Text,
            Isbn = isbnTextBox.Text,
            PublisherId = publisherComboBox.SelectedValue is int p && p > 0 ? p : null,
            DomainId = (domainComboBox.SelectedItem as Domain)?.Id ?? 0,
            Year = ParseOptionalInt(yearTextBox.Text, nameof(NewBook.Year), "Anul", errors),
            Pages = ParseOptionalInt(pagesTextBox.Text, nameof(NewBook.Pages), "Numărul de pagini", errors),
            Language = languageComboBox.Text,
            CopyCount = (int)copiesNumeric.Value,
            Price = priceNumeric.Value,
            Shelf = shelfTextBox.Text,
            AcquisitionDate = acquisitionDatePicker.Value.Date
        };
        book.AuthorIds.AddRange(_selectedAuthors.Select(a => a.Id));
        return book;
    }

    private static int? ParseOptionalInt(string text, string field, string label, List<ValidationError> errors)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        if (int.TryParse(text.Trim(), out int value)) return value;
        errors.Add(new(field, $"{label} trebuie să fie un număr întreg."));
        return null;
    }

    private void saveButton_Click(object sender, EventArgs e)
    {
        var errors = new List<ValidationError>();
        NewBook book = ReadFields(errors);
        // erorile de conversie, apoi regulile (fara a repeta un camp deja semnalat)
        errors.AddRange(NewBookValidator.Validate(book, DateTime.Today)
            .Where(v => !errors.Any(p => p.Field == v.Field)));
        // in ordinea campurilor din formular
        List<string> order = [.. _fields.Keys];
        errors = [.. errors.OrderBy(v => order.IndexOf(v.Field))];
        ShowErrors(errors);
        if (errors.Count > 0) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            Result = _books.Add(book);
            AppLog.Info($"Carte noua: {Result.BookId}, exemplarele {string.Join(", ", Result.InventoryCodes)}");
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            string message = AppLog.Failure(this, ex);
            if (DatabaseErrors.ConstraintName(ex) == "UK_CARTI_ISBN")
                ShowErrors([new ValidationError(nameof(NewBook.Isbn), message)]);
            else
                errorsLabel.Text = message;
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void ShowErrors(IReadOnlyList<ValidationError> errors)
    {
        errorProvider.Clear();
        foreach (ValidationError error in errors)
        {
            if (_fields.TryGetValue(error.Field, out Control? control))
                errorProvider.SetError(control, error.Message);
        }
        errorsLabel.Text = string.Join(Environment.NewLine, errors.Select(e => "• " + e.Message));
    }
}
