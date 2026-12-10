namespace ELibrary.App;

partial class LoansForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        DataGridViewCellStyle dateStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle numberStyle = new DataGridViewCellStyle();
        filterPanel = new TableLayoutPanel();
        searchLabel = new Label();
        searchTextBox = new TextBox();
        loansGrid = new DataGridView();
        readerColumn = new DataGridViewTextBoxColumn();
        titleColumn = new DataGridViewTextBoxColumn();
        codeColumn = new DataGridViewTextBoxColumn();
        loanDateColumn = new DataGridViewTextBoxColumn();
        dueDateColumn = new DataGridViewTextBoxColumn();
        overdueColumn = new DataGridViewTextBoxColumn();
        loansBindingSource = new BindingSource(components);
        buttonsPanel = new FlowLayoutPanel();
        lendButton = new Button();
        returnButton = new Button();
        extendButton = new Button();
        summaryLabel = new Label();
        messageLabel = new Label();
        searchTimer = new System.Windows.Forms.Timer(components);
        filterPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)loansGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)loansBindingSource).BeginInit();
        buttonsPanel.SuspendLayout();
        SuspendLayout();
        //
        // filterPanel
        //
        filterPanel.ColumnCount = 2;
        filterPanel.ColumnStyles.Add(new ColumnStyle());
        filterPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        filterPanel.Controls.Add(searchLabel, 0, 0);
        filterPanel.Controls.Add(searchTextBox, 1, 0);
        filterPanel.Dock = DockStyle.Top;
        filterPanel.Location = new Point(0, 0);
        filterPanel.Name = "filterPanel";
        filterPanel.Padding = new Padding(6, 8, 6, 4);
        filterPanel.RowCount = 1;
        filterPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        filterPanel.Size = new Size(940, 41);
        filterPanel.TabIndex = 0;
        //
        // searchLabel
        //
        searchLabel.Anchor = AnchorStyles.Left;
        searchLabel.AutoSize = true;
        searchLabel.Name = "searchLabel";
        searchLabel.TabIndex = 0;
        searchLabel.Text = "&Caută:";
        //
        // searchTextBox
        //
        searchTextBox.Dock = DockStyle.Fill;
        searchTextBox.Name = "searchTextBox";
        searchTextBox.PlaceholderText = "cititor, titlu sau cod de inventar";
        searchTextBox.TabIndex = 1;
        searchTextBox.TextChanged += searchTextBox_TextChanged;
        //
        // loansGrid
        //
        loansGrid.AllowUserToAddRows = false;
        loansGrid.AllowUserToDeleteRows = false;
        loansGrid.AutoGenerateColumns = false;
        loansGrid.BackgroundColor = SystemColors.Window;
        loansGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        loansGrid.Columns.AddRange(new DataGridViewColumn[] { readerColumn, titleColumn, codeColumn, loanDateColumn, dueDateColumn, overdueColumn });
        loansGrid.DataSource = loansBindingSource;
        loansGrid.Dock = DockStyle.Fill;
        loansGrid.MultiSelect = false;
        loansGrid.Name = "loansGrid";
        loansGrid.ReadOnly = true;
        loansGrid.RowHeadersVisible = false;
        loansGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        loansGrid.TabIndex = 1;
        loansGrid.CellFormatting += loansGrid_CellFormatting;
        //
        // readerColumn
        //
        readerColumn.DataPropertyName = "Reader";
        readerColumn.HeaderText = "Cititor";
        readerColumn.Name = "readerColumn";
        readerColumn.ReadOnly = true;
        readerColumn.Width = 170;
        //
        // titleColumn
        //
        titleColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        titleColumn.DataPropertyName = "Title";
        titleColumn.HeaderText = "Titlu";
        titleColumn.Name = "titleColumn";
        titleColumn.ReadOnly = true;
        //
        // codeColumn
        //
        codeColumn.DataPropertyName = "InventoryCode";
        codeColumn.HeaderText = "Exemplar";
        codeColumn.Name = "codeColumn";
        codeColumn.ReadOnly = true;
        codeColumn.Width = 80;
        //
        // loanDateColumn
        //
        loanDateColumn.DataPropertyName = "LoanDate";
        dateStyle.Format = "dd.MM.yyyy";
        loanDateColumn.DefaultCellStyle = dateStyle;
        loanDateColumn.HeaderText = "Împrumutat";
        loanDateColumn.Name = "loanDateColumn";
        loanDateColumn.ReadOnly = true;
        loanDateColumn.Width = 90;
        //
        // dueDateColumn
        //
        dueDateColumn.DataPropertyName = "DueDate";
        dueDateColumn.DefaultCellStyle = dateStyle;
        dueDateColumn.HeaderText = "Scadența";
        dueDateColumn.Name = "dueDateColumn";
        dueDateColumn.ReadOnly = true;
        dueDateColumn.Width = 90;
        //
        // overdueColumn
        //
        overdueColumn.DataPropertyName = "DaysOverdue";
        numberStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        overdueColumn.DefaultCellStyle = numberStyle;
        overdueColumn.HeaderText = "Zile întârziere";
        overdueColumn.Name = "overdueColumn";
        overdueColumn.ReadOnly = true;
        overdueColumn.Width = 80;
        //
        // loansBindingSource
        //
        loansBindingSource.CurrentChanged += loansBindingSource_CurrentChanged;
        //
        // buttonsPanel
        //
        buttonsPanel.Controls.Add(lendButton);
        buttonsPanel.Controls.Add(returnButton);
        buttonsPanel.Controls.Add(extendButton);
        buttonsPanel.Controls.Add(summaryLabel);
        buttonsPanel.Dock = DockStyle.Bottom;
        buttonsPanel.Name = "buttonsPanel";
        buttonsPanel.Padding = new Padding(6);
        buttonsPanel.Size = new Size(940, 46);
        buttonsPanel.TabIndex = 2;
        //
        // lendButton
        //
        lendButton.Name = "lendButton";
        lendButton.Size = new Size(110, 28);
        lendButton.TabIndex = 0;
        lendButton.Text = "Î&mprumută...";
        lendButton.UseVisualStyleBackColor = true;
        lendButton.Click += lendButton_Click;
        //
        // returnButton
        //
        returnButton.Name = "returnButton";
        returnButton.Size = new Size(110, 28);
        returnButton.TabIndex = 1;
        returnButton.Text = "&Returnează";
        returnButton.UseVisualStyleBackColor = true;
        returnButton.Click += returnButton_Click;
        //
        // extendButton
        //
        extendButton.Name = "extendButton";
        extendButton.Size = new Size(130, 28);
        extendButton.TabIndex = 2;
        extendButton.Text = "&Prelungește 7 zile";
        extendButton.UseVisualStyleBackColor = true;
        extendButton.Click += extendButton_Click;
        //
        // summaryLabel
        //
        summaryLabel.Anchor = AnchorStyles.Left;
        summaryLabel.AutoSize = true;
        summaryLabel.Margin = new Padding(16, 0, 3, 0);
        summaryLabel.Name = "summaryLabel";
        summaryLabel.TabIndex = 3;
        //
        // messageLabel
        //
        messageLabel.BorderStyle = BorderStyle.FixedSingle;
        messageLabel.Dock = DockStyle.Bottom;
        messageLabel.Name = "messageLabel";
        messageLabel.Padding = new Padding(6, 0, 0, 0);
        messageLabel.Size = new Size(940, 26);
        messageLabel.TabIndex = 3;
        messageLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // searchTimer
        //
        searchTimer.Interval = 300;
        searchTimer.Tick += searchTimer_Tick;
        //
        // LoansForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(940, 520);
        Controls.Add(loansGrid);
        Controls.Add(buttonsPanel);
        Controls.Add(messageLabel);
        Controls.Add(filterPanel);
        MinimumSize = new Size(640, 400);
        Name = "LoansForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Împrumuturi în curs";
        Load += LoansForm_Load;
        filterPanel.ResumeLayout(false);
        filterPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)loansGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)loansBindingSource).EndInit();
        buttonsPanel.ResumeLayout(false);
        buttonsPanel.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel filterPanel;
    private Label searchLabel;
    private TextBox searchTextBox;
    private DataGridView loansGrid;
    private DataGridViewTextBoxColumn readerColumn;
    private DataGridViewTextBoxColumn titleColumn;
    private DataGridViewTextBoxColumn codeColumn;
    private DataGridViewTextBoxColumn loanDateColumn;
    private DataGridViewTextBoxColumn dueDateColumn;
    private DataGridViewTextBoxColumn overdueColumn;
    private BindingSource loansBindingSource;
    private FlowLayoutPanel buttonsPanel;
    private Button lendButton;
    private Button returnButton;
    private Button extendButton;
    private Label summaryLabel;
    private Label messageLabel;
    private System.Windows.Forms.Timer searchTimer;
}
