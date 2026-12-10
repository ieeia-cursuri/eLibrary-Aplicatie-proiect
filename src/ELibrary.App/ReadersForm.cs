using ELibrary.Core;
using ELibrary.Core.Models;
using ELibrary.Core.Security;
using ELibrary.Data;

namespace ELibrary.App;

/// <summary>
/// Lista cititorilor, cu cautare dupa nume si butoanele Adauga / Modifica / Sterge.
/// Adaugarea si modificarea se fac in fereastra modala ReaderEditForm.
/// </summary>
public partial class ReadersForm : Form
{
    private readonly ConnectionFactory _database;
    private readonly ReaderRepository _readers;

    public ReadersForm(ConnectionFactory database)
    {
        InitializeComponent();
        _database = database;
        _readers = new ReaderRepository(database);
        deleteButton.Visible = AppSession.Can(Permission.DeleteReaders);   // doar administratorul sterge cititori
    }

    private void ReadersForm_Load(object sender, EventArgs e)
    {
        LoadReaders();
    }

    /// <summary>Reciteste lista; optional selecteaza cititorul cu cheia data.</summary>
    private void LoadReaders(int? selectId = null)
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            IReadOnlyList<ReaderRow> rows = _readers.Search(searchTextBox.Text, showInactiveCheckBox.Checked);
            readersBindingSource.DataSource = rows;
            summaryLabel.Text = RomanianText.Count(rows.Count, "cititor", "cititori");
            if (selectId is int id)
            {
                int index = rows.ToList().FindIndex(r => r.Id == id);
                if (index >= 0) readersBindingSource.Position = index;
            }
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            Cursor = Cursors.Default;
            UpdateButtons();
        }
    }

    private ReaderRow? Selected => readersBindingSource.Current as ReaderRow;

    // Modifica si Sterge au sens doar cand este selectat un cititor
    private void UpdateButtons()
    {
        editButton.Enabled = cardButton.Enabled = deleteButton.Enabled = Selected is not null;
    }

    private void readersBindingSource_CurrentChanged(object sender, EventArgs e) => UpdateButtons();

    private void searchTextBox_TextChanged(object sender, EventArgs e)
    {
        searchTimer.Stop();
        searchTimer.Start();
    }

    private void searchTimer_Tick(object sender, EventArgs e)
    {
        searchTimer.Stop();
        LoadReaders();
    }

    private void showInactiveCheckBox_CheckedChanged(object sender, EventArgs e) => LoadReaders();

    private void addButton_Click(object sender, EventArgs e)
    {
        using var form = new ReaderEditForm(_readers);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            LoadReaders(form.ReaderId);
        }
    }

    private void editButton_Click(object sender, EventArgs e)
    {
        if (Selected is not ReaderRow row) return;
        try
        {
            // citim cititorul intreg (lista are doar coloanele afisate)
            Reader? reader = _readers.GetById(row.Id);
            if (reader is null)
            {
                MessageBox.Show(this, "Cititorul nu mai există.", "Cititori", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadReaders();
                return;
            }
            using var form = new ReaderEditForm(_readers, reader);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadReaders(row.Id);
            }
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    // Fisa cititorului: fereastra nemodala; se pot deschide mai multe fise deodata
    private void cardButton_Click(object sender, EventArgs e)
    {
        if (Selected is not ReaderRow row) return;
        new ReaderCardForm(_database, row.Id).Show(this);
    }

    // dublu clic pe un rand = Modifica
    private void readersGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) editButton.PerformClick();
    }

    private void deleteButton_Click(object sender, EventArgs e)
    {
        if (Selected is not ReaderRow row) return;
        if (MessageBox.Show(this, $"Ștergeți cititorul {row.FullName}?", "Cititori",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            return;
        }
        try
        {
            _readers.Delete(row.Id);
            AppLog.Info($"Cititor sters: {row.Id}");
            LoadReaders();
        }
        catch (Exception ex)
        {
            // de exemplu ORA-02292: cititorul are imprumuturi
            ShowError(ex);
        }
    }

    // cititorii inactivi apar cu gri
    private void readersGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (readersGrid.Rows[e.RowIndex].DataBoundItem is ReaderRow { IsActive: false })
        {
            e.CellStyle!.ForeColor = Color.Gray;
        }
    }

    private void ShowError(Exception ex)
    {
        MessageBox.Show(this, AppLog.Failure(this, ex), "Cititori", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
