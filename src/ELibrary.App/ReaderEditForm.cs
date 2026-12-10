using ELibrary.Core.Models;
using ELibrary.Core.Validation;
using ELibrary.Data;

namespace ELibrary.App;

/// <summary>
/// Formularul modal de adaugare sau modificare a unui cititor.
/// Validarea are doua niveluri: regulile din ReaderValidator (inainte de salvare)
/// si constrangerile bazei de date (la salvare: e-mail unic).
/// </summary>
public partial class ReaderEditForm : Form
{
    private readonly ReaderRepository _readers;
    private readonly Reader _reader;

    /// <summary>Campul fiecarei proprietati, ca sa afisam eroarea langa el.</summary>
    private readonly Dictionary<string, Control> _fields;

    /// <param name="reader">Cititorul de modificat; null pentru un cititor nou.</param>
    public ReaderEditForm(ReaderRepository readers, Reader? reader = null)
    {
        InitializeComponent();
        _readers = readers;
        _reader = reader ?? new Reader();
        _fields = new()
        {
            [nameof(Reader.LastName)] = lastNameTextBox,
            [nameof(Reader.FirstName)] = firstNameTextBox,
            [nameof(Reader.Email)] = emailTextBox,
            [nameof(Reader.Phone)] = phoneTextBox,
            [nameof(Reader.BirthDate)] = birthDatePicker,
            [nameof(Reader.EnrollmentDate)] = enrollmentDatePicker,
            [nameof(Reader.CategoryId)] = categoryComboBox,
        };
        Text = _reader.Id == 0 ? "Cititor nou" : $"Modificare: {_reader.FullName}";
    }

    /// <summary>Cheia cititorului salvat (noua, pentru un cititor adaugat).</summary>
    public int ReaderId => _reader.Id;

    private void ReaderEditForm_Load(object sender, EventArgs e)
    {
        try
        {
            categoryComboBox.DataSource = _readers.GetCategories();
        }
        catch (Exception ex)
        {
            errorsLabel.Text = AppLog.Failure(this, ex);
            saveButton.Enabled = false;
            return;
        }
        ShowReader();
    }

    // din obiect in controale
    private void ShowReader()
    {
        lastNameTextBox.Text = _reader.LastName;
        firstNameTextBox.Text = _reader.FirstName;
        emailTextBox.Text = _reader.Email;
        phoneTextBox.Text = _reader.Phone;
        // DateTimePicker nu accepta null: caseta bifata arata ca data este completata.
        // Ordinea conteaza: atribuirea lui Value bifeaza caseta, deci Checked se seteaza dupa.
        birthDatePicker.Value = _reader.BirthDate ?? new DateTime(2005, 1, 1);
        birthDatePicker.Checked = _reader.BirthDate.HasValue;
        enrollmentDatePicker.Value = _reader.EnrollmentDate;
        if (_reader.CategoryId > 0) categoryComboBox.SelectedValue = _reader.CategoryId;
        else categoryComboBox.SelectedIndex = -1;   // cititor nou: categoria trebuie aleasa
        activeCheckBox.Checked = _reader.IsActive;
    }

    // din controale in obiect
    private void ReadFields()
    {
        _reader.LastName = lastNameTextBox.Text;
        _reader.FirstName = firstNameTextBox.Text;
        _reader.Email = emailTextBox.Text;
        _reader.Phone = phoneTextBox.Text;
        _reader.BirthDate = birthDatePicker.Checked ? birthDatePicker.Value.Date : null;
        _reader.EnrollmentDate = enrollmentDatePicker.Value.Date;
        _reader.CategoryId = categoryComboBox.SelectedValue is int id ? id : 0;
        _reader.IsActive = activeCheckBox.Checked;
    }

    private void saveButton_Click(object sender, EventArgs e)
    {
        ReadFields();

        // 1. regulile aplicatiei: fara drum pana la server daca datele sunt gresite
        IReadOnlyList<ValidationError> errors = ReaderValidator.Validate(_reader, DateTime.Today);
        ShowErrors(errors);
        if (errors.Count > 0) return;

        // 2. salvarea; baza poate refuza (de exemplu, e-mail folosit de alt cititor)
        try
        {
            if (_reader.Id == 0)
            {
                _reader.Id = _readers.Insert(_reader);
                AppLog.Info($"Cititor nou: {_reader.Id}");
            }
            else if (!_readers.Update(_reader))
            {
                errorsLabel.Text = "Cititorul nu mai există: a fost șters între timp.";
                return;
            }
            else
            {
                AppLog.Info($"Cititor modificat: {_reader.Id}");
            }
        }
        catch (Exception ex)
        {
            string message = AppLog.Failure(this, ex);
            if (DatabaseErrors.ConstraintName(ex) == "UK_CITITORI_EMAIL")
                ShowErrors([new ValidationError(nameof(Reader.Email), message)]);
            else
                errorsLabel.Text = message;
            return;
        }

        DialogResult = DialogResult.OK;   // inchide fereastra modala; ShowDialog intoarce OK
    }

    /// <summary>Iconita ErrorProvider langa fiecare camp gresit, plus lista erorilor jos.</summary>
    private void ShowErrors(IReadOnlyList<ValidationError> errors)
    {
        errorProvider.Clear();
        foreach (ValidationError error in errors)
        {
            if (_fields.TryGetValue(error.Field, out Control? control))
                errorProvider.SetError(control, error.Message);
        }
        errorsLabel.Text = string.Join(Environment.NewLine, errors.Select(e => "• " + e.Message));
        if (errors.Count > 0 && _fields.TryGetValue(errors[0].Field, out Control? first))
            first.Focus();   // cursorul, in primul camp gresit
    }
}
