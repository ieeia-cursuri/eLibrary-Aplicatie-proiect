using ELibrary.Core;
using ELibrary.Core.Models;
using ELibrary.Data;

namespace ELibrary.App;

/// <summary>
/// Fisa cititorului: sus datele si situatia lui (master), in tab-uri istoricul imprumuturilor
/// si penalitatile (detaliile). Din tab-ul penalitatilor se poate incasa o penalitate.
/// </summary>
public partial class ReaderCardForm : Form
{
    private readonly ReaderCardRepository _cards;
    private readonly int _readerId;
    private ReaderCard? _card;

    public ReaderCardForm(ConnectionFactory database, int readerId)
    {
        InitializeComponent();
        _cards = new ReaderCardRepository(database);
        _readerId = readerId;
    }

    private void ReaderCardForm_Load(object sender, EventArgs e) => LoadCard();

    /// <summary>Citeste fisa si detaliile; se apeleaza din nou dupa o incasare.</summary>
    private void LoadCard()
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            _card = _cards.GetCard(_readerId);
            if (_card is null)
            {
                MessageBox.Show(this, "Cititorul nu mai există.", "Fișa cititorului", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }
            ShowCard(_card);

            IReadOnlyList<LoanHistoryItem> loans = _cards.GetLoanHistory(_readerId);
            loansBindingSource.DataSource = loans;
            loansTab.Text = $"Împrumuturi ({loans.Count})";

            IReadOnlyList<PenaltyItem> penalties = _cards.GetPenalties(_readerId);
            penaltiesBindingSource.DataSource = penalties;
            penaltiesTab.Text = $"Penalități ({penalties.Count})";
            decimal paid = penalties.Where(p => p.IsPaid).Sum(p => p.Amount);
            penaltiesTotalLabel.Text = $"Plătite: {paid:N2} lei · neplătite: {_card.UnpaidPenalties:N2} lei";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, AppLog.Failure(this, ex), "Fișa cititorului", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
            UpdatePayButton();
        }
    }

    // datele master, in etichetele de sus
    private void ShowCard(ReaderCard card)
    {
        Text = "Fișa cititorului: " + card.FullName;
        nameLabel.Text = card.FullName;
        categoryValue.Text = $"{card.Category}: {RomanianText.Count(card.MaxLoans, "carte", "cărți")}, " +
                             $"{RomanianText.Count(card.LoanDays, "zi", "zile")}, {card.PenaltyPerDay:N2} lei/zi întârziere";
        emailValue.Text = card.Email ?? "—";
        phoneValue.Text = card.Phone ?? "—";
        enrolledValue.Text = card.EnrollmentDate.ToString("dd.MM.yyyy");
        stateValue.Text = card.IsActive ? "activ" : "inactiv";
        stateValue.ForeColor = card.IsActive ? SystemColors.ControlText : Color.Firebrick;

        ratingValue.Text = card.Rating;
        ratingValue.ForeColor = ReaderRating.IsWarning(card.Rating) ? Color.DarkOrange : Color.ForestGreen;
        ratingExplainValue.Text = ReaderRating.Explain(card.Rating);

        loansValue.Text = $"{card.OpenLoans} din {card.MaxLoans}" +
                          (card.OverdueLoans > 0 ? $", {RomanianText.Count(card.OverdueLoans, "restant", "restante")}" : "");
        loansValue.ForeColor = card.OverdueLoans > 0 ? Color.Firebrick : SystemColors.ControlText;
        penaltiesValue.Text = $"{card.UnpaidPenalties:N2} lei";
        penaltiesValue.ForeColor = card.UnpaidPenalties > 0 ? Color.Firebrick : SystemColors.ControlText;
        canBorrowValue.Text = card.CanBorrow ? "DA" : "NU";
        canBorrowValue.ForeColor = card.CanBorrow ? Color.ForestGreen : Color.Firebrick;
    }

    // Situatia unui imprumut depinde de data de azi: coloana nu este legata, o calculam la afisare
    private void loansGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (loansGrid.Rows[e.RowIndex].DataBoundItem is not LoanHistoryItem loan) return;
        if (loansGrid.Columns[e.ColumnIndex] == loanStatusColumn)
        {
            e.Value = loan.StatusText(DateTime.Today);
            e.FormattingApplied = true;
        }
        if (loan.DaysLate(DateTime.Today) > 0) e.CellStyle!.ForeColor = Color.Firebrick;
        else if (loan.IsOpen) e.CellStyle!.ForeColor = Color.RoyalBlue;   // in curs, la timp
    }

    private void penaltiesGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (penaltiesGrid.Rows[e.RowIndex].DataBoundItem is PenaltyItem { IsPaid: false })
            e.CellStyle!.ForeColor = Color.Firebrick;
    }

    private PenaltyItem? SelectedPenalty => penaltiesBindingSource.Current as PenaltyItem;

    private void penaltiesBindingSource_CurrentChanged(object sender, EventArgs e) => UpdatePayButton();

    // Incaseaza: doar pentru o penalitate neplatita
    private void UpdatePayButton() => payButton.Enabled = SelectedPenalty is { IsPaid: false };

    private void payButton_Click(object sender, EventArgs e)
    {
        if (SelectedPenalty is not { IsPaid: false } penalty || _card is null) return;
        if (MessageBox.Show(this, $"Încasați {penalty.Amount:N2} lei de la {_card.FullName}?", "Încasare",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }
        try
        {
            if (!_cards.PayPenalty(penalty.PenaltyId))
            {
                // alt bibliotecar a incasat-o intre timp (UPDATE-ul a modificat 0 linii)
                MessageBox.Show(this, "Penalitatea a fost deja încasată.", "Încasare", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                AppLog.Info($"Penalitate incasata: {penalty.PenaltyId}, {penalty.Amount:0.00} lei");
            }
            LoadCard();   // situatia cititorului se schimba: penalitati, poate imprumuta
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, AppLog.Failure(this, ex), "Încasare", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
