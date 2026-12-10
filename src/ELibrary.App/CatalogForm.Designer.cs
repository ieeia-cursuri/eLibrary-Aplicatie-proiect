namespace ELibrary.App;

partial class CatalogForm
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
        DataGridViewCellStyle numberStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle priceStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle dateStyle = new DataGridViewCellStyle();
        filterPanel = new TableLayoutPanel();
        searchLabel = new Label();
        searchTextBox = new TextBox();
        domainLabel = new Label();
        domainComboBox = new ComboBox();
        newBookButton = new Button();
        splitContainer = new SplitContainer();
        booksGrid = new DataGridView();
        titleColumn = new DataGridViewTextBoxColumn();
        authorsColumn = new DataGridViewTextBoxColumn();
        domainColumn = new DataGridViewTextBoxColumn();
        yearColumn = new DataGridViewTextBoxColumn();
        copiesColumn = new DataGridViewTextBoxColumn();
        availableColumn = new DataGridViewTextBoxColumn();
        booksBindingSource = new BindingSource(components);
        summaryLabel = new Label();
        copiesGrid = new DataGridView();
        inventoryCodeColumn = new DataGridViewTextBoxColumn();
        copyStateColumn = new DataGridViewTextBoxColumn();
        copyStatusColumn = new DataGridViewTextBoxColumn();
        shelfColumn = new DataGridViewTextBoxColumn();
        priceColumn = new DataGridViewTextBoxColumn();
        acquisitionColumn = new DataGridViewTextBoxColumn();
        copiesBindingSource = new BindingSource(components);
        copiesLabel = new Label();
        searchTimer = new System.Windows.Forms.Timer(components);
        filterPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
        splitContainer.Panel1.SuspendLayout();
        splitContainer.Panel2.SuspendLayout();
        splitContainer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)booksGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)booksBindingSource).BeginInit();
        ((System.ComponentModel.ISupportInitialize)copiesGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)copiesBindingSource).BeginInit();
        SuspendLayout();
        //
        // filterPanel
        //
        filterPanel.ColumnCount = 5;
        filterPanel.ColumnStyles.Add(new ColumnStyle());
        filterPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        filterPanel.ColumnStyles.Add(new ColumnStyle());
        filterPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        filterPanel.ColumnStyles.Add(new ColumnStyle());
        filterPanel.Controls.Add(searchLabel, 0, 0);
        filterPanel.Controls.Add(searchTextBox, 1, 0);
        filterPanel.Controls.Add(domainLabel, 2, 0);
        filterPanel.Controls.Add(domainComboBox, 3, 0);
        filterPanel.Controls.Add(newBookButton, 4, 0);
        filterPanel.Dock = DockStyle.Top;
        filterPanel.Location = new Point(0, 0);
        filterPanel.Name = "filterPanel";
        filterPanel.Padding = new Padding(6, 8, 6, 4);
        filterPanel.RowCount = 1;
        filterPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        filterPanel.Size = new Size(1000, 41);
        filterPanel.TabIndex = 0;
        //
        // searchLabel
        //
        searchLabel.Anchor = AnchorStyles.Left;
        searchLabel.AutoSize = true;
        searchLabel.Location = new Point(9, 15);
        searchLabel.Name = "searchLabel";
        searchLabel.Size = new Size(152, 15);
        searchLabel.TabIndex = 0;
        searchLabel.Text = "&Caută (titlu sau autor):";
        //
        // searchTextBox
        //
        searchTextBox.Dock = DockStyle.Fill;
        searchTextBox.Location = new Point(167, 11);
        searchTextBox.Name = "searchTextBox";
        searchTextBox.PlaceholderText = "de exemplu: rebreanu, dune, baze de date";
        searchTextBox.Size = new Size(470, 23);
        searchTextBox.TabIndex = 1;
        searchTextBox.TextChanged += searchTextBox_TextChanged;
        searchTextBox.KeyDown += searchTextBox_KeyDown;
        //
        // domainLabel
        //
        domainLabel.Anchor = AnchorStyles.Left;
        domainLabel.AutoSize = true;
        domainLabel.Location = new Point(643, 15);
        domainLabel.Name = "domainLabel";
        domainLabel.Size = new Size(57, 15);
        domainLabel.TabIndex = 2;
        domainLabel.Text = "&Domeniu:";
        //
        // domainComboBox
        //
        domainComboBox.Dock = DockStyle.Fill;
        domainComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        domainComboBox.Location = new Point(706, 11);
        domainComboBox.MaxDropDownItems = 14;
        domainComboBox.Name = "domainComboBox";
        domainComboBox.Size = new Size(285, 23);
        domainComboBox.TabIndex = 3;
        domainComboBox.SelectionChangeCommitted += domainComboBox_SelectionChangeCommitted;
        // 
        // newBookButton
        // 
        newBookButton.Anchor = AnchorStyles.Left;
        newBookButton.Margin = new Padding(12, 3, 3, 3);
        newBookButton.Name = "newBookButton";
        newBookButton.Size = new Size(100, 26);
        newBookButton.TabIndex = 4;
        newBookButton.Text = "Carte &nouă...";
        newBookButton.UseVisualStyleBackColor = true;
        newBookButton.Click += newBookButton_Click;
        //
        // splitContainer
        //
        splitContainer.Dock = DockStyle.Fill;
        splitContainer.Location = new Point(0, 41);
        splitContainer.Name = "splitContainer";
        splitContainer.Orientation = Orientation.Horizontal;
        //
        // splitContainer.Panel1
        //
        splitContainer.Panel1.Controls.Add(booksGrid);
        splitContainer.Panel1.Controls.Add(summaryLabel);
        //
        // splitContainer.Panel2
        //
        splitContainer.Panel2.Controls.Add(copiesGrid);
        splitContainer.Panel2.Controls.Add(copiesLabel);
        splitContainer.Size = new Size(1000, 579);
        splitContainer.SplitterDistance = 370;
        splitContainer.TabIndex = 1;
        //
        // booksGrid
        //
        booksGrid.AllowUserToAddRows = false;
        booksGrid.AllowUserToDeleteRows = false;
        booksGrid.AutoGenerateColumns = false;
        booksGrid.BackgroundColor = SystemColors.Window;
        booksGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        booksGrid.Columns.AddRange(new DataGridViewColumn[] { titleColumn, authorsColumn, domainColumn, yearColumn, copiesColumn, availableColumn });
        booksGrid.DataSource = booksBindingSource;
        booksGrid.Dock = DockStyle.Fill;
        booksGrid.Location = new Point(0, 0);
        booksGrid.MultiSelect = false;
        booksGrid.Name = "booksGrid";
        booksGrid.ReadOnly = true;
        booksGrid.RowHeadersVisible = false;
        booksGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        booksGrid.Size = new Size(1000, 345);
        booksGrid.TabIndex = 0;
        booksGrid.CellFormatting += booksGrid_CellFormatting;
        //
        // titleColumn
        //
        titleColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        titleColumn.DataPropertyName = "Title";
        titleColumn.FillWeight = 55F;
        titleColumn.HeaderText = "Titlu";
        titleColumn.Name = "titleColumn";
        titleColumn.ReadOnly = true;
        //
        // authorsColumn
        //
        authorsColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        authorsColumn.DataPropertyName = "Authors";
        authorsColumn.FillWeight = 45F;
        authorsColumn.HeaderText = "Autori";
        authorsColumn.Name = "authorsColumn";
        authorsColumn.ReadOnly = true;
        //
        // domainColumn
        //
        domainColumn.DataPropertyName = "Domain";
        domainColumn.HeaderText = "Domeniu";
        domainColumn.Name = "domainColumn";
        domainColumn.ReadOnly = true;
        domainColumn.Width = 140;
        //
        // yearColumn
        //
        yearColumn.DataPropertyName = "Year";
        numberStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        yearColumn.DefaultCellStyle = numberStyle;
        yearColumn.HeaderText = "Anul";
        yearColumn.Name = "yearColumn";
        yearColumn.ReadOnly = true;
        yearColumn.Width = 55;
        //
        // copiesColumn
        //
        copiesColumn.DataPropertyName = "Copies";
        copiesColumn.DefaultCellStyle = numberStyle;
        copiesColumn.HeaderText = "Exemplare";
        copiesColumn.Name = "copiesColumn";
        copiesColumn.ReadOnly = true;
        copiesColumn.Width = 75;
        //
        // availableColumn
        //
        availableColumn.DataPropertyName = "Available";
        availableColumn.DefaultCellStyle = numberStyle;
        availableColumn.HeaderText = "Disponibile";
        availableColumn.Name = "availableColumn";
        availableColumn.ReadOnly = true;
        availableColumn.Width = 80;
        //
        // booksBindingSource
        //
        booksBindingSource.CurrentChanged += booksBindingSource_CurrentChanged;
        //
        // summaryLabel
        //
        summaryLabel.Dock = DockStyle.Bottom;
        summaryLabel.Location = new Point(0, 345);
        summaryLabel.Name = "summaryLabel";
        summaryLabel.Padding = new Padding(6, 0, 0, 0);
        summaryLabel.Size = new Size(1000, 25);
        summaryLabel.TabIndex = 1;
        summaryLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // copiesGrid
        //
        copiesGrid.AllowUserToAddRows = false;
        copiesGrid.AllowUserToDeleteRows = false;
        copiesGrid.AutoGenerateColumns = false;
        copiesGrid.BackgroundColor = SystemColors.Window;
        copiesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        copiesGrid.Columns.AddRange(new DataGridViewColumn[] { inventoryCodeColumn, copyStateColumn, copyStatusColumn, shelfColumn, priceColumn, acquisitionColumn });
        copiesGrid.DataSource = copiesBindingSource;
        copiesGrid.Dock = DockStyle.Fill;
        copiesGrid.Location = new Point(0, 25);
        copiesGrid.Name = "copiesGrid";
        copiesGrid.ReadOnly = true;
        copiesGrid.RowHeadersVisible = false;
        copiesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        copiesGrid.Size = new Size(1000, 180);
        copiesGrid.TabIndex = 1;
        copiesGrid.CellFormatting += copiesGrid_CellFormatting;
        //
        // inventoryCodeColumn
        //
        inventoryCodeColumn.DataPropertyName = "InventoryCode";
        inventoryCodeColumn.HeaderText = "Cod de inventar";
        inventoryCodeColumn.Name = "inventoryCodeColumn";
        inventoryCodeColumn.ReadOnly = true;
        inventoryCodeColumn.Width = 110;
        //
        // copyStateColumn
        //
        copyStateColumn.DataPropertyName = "State";
        copyStateColumn.HeaderText = "Starea";
        copyStateColumn.Name = "copyStateColumn";
        copyStateColumn.ReadOnly = true;
        //
        // copyStatusColumn
        //
        copyStatusColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        copyStatusColumn.DataPropertyName = "StatusText";
        copyStatusColumn.HeaderText = "Situația";
        copyStatusColumn.Name = "copyStatusColumn";
        copyStatusColumn.ReadOnly = true;
        //
        // shelfColumn
        //
        shelfColumn.DataPropertyName = "Shelf";
        shelfColumn.HeaderText = "Raftul";
        shelfColumn.Name = "shelfColumn";
        shelfColumn.ReadOnly = true;
        shelfColumn.Width = 70;
        //
        // priceColumn
        //
        priceColumn.DataPropertyName = "Price";
        priceStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        priceStyle.Format = "N2";
        priceColumn.DefaultCellStyle = priceStyle;
        priceColumn.HeaderText = "Prețul (lei)";
        priceColumn.Name = "priceColumn";
        priceColumn.ReadOnly = true;
        priceColumn.Width = 85;
        //
        // acquisitionColumn
        //
        acquisitionColumn.DataPropertyName = "AcquisitionDate";
        dateStyle.Format = "dd.MM.yyyy";
        acquisitionColumn.DefaultCellStyle = dateStyle;
        acquisitionColumn.HeaderText = "Achiziționat";
        acquisitionColumn.Name = "acquisitionColumn";
        acquisitionColumn.ReadOnly = true;
        acquisitionColumn.Width = 95;
        //
        // copiesLabel
        //
        copiesLabel.Dock = DockStyle.Top;
        copiesLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        copiesLabel.Location = new Point(0, 0);
        copiesLabel.Name = "copiesLabel";
        copiesLabel.Padding = new Padding(6, 0, 0, 0);
        copiesLabel.Size = new Size(1000, 25);
        copiesLabel.TabIndex = 0;
        copiesLabel.Text = "Exemplarele cărții selectate";
        copiesLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // searchTimer
        //
        searchTimer.Interval = 300;
        searchTimer.Tick += searchTimer_Tick;
        //
        // CatalogForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 620);
        Controls.Add(splitContainer);
        Controls.Add(filterPanel);
        MinimumSize = new Size(700, 450);
        Name = "CatalogForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Catalog";
        Load += CatalogForm_Load;
        FormClosed += CatalogForm_FormClosed;
        filterPanel.ResumeLayout(false);
        filterPanel.PerformLayout();
        splitContainer.Panel1.ResumeLayout(false);
        splitContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
        splitContainer.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)booksGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)booksBindingSource).EndInit();
        ((System.ComponentModel.ISupportInitialize)copiesGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)copiesBindingSource).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel filterPanel;
    private Label searchLabel;
    private TextBox searchTextBox;
    private Label domainLabel;
    private ComboBox domainComboBox;
    private Button newBookButton;
    private SplitContainer splitContainer;
    private DataGridView booksGrid;
    private DataGridViewTextBoxColumn titleColumn;
    private DataGridViewTextBoxColumn authorsColumn;
    private DataGridViewTextBoxColumn domainColumn;
    private DataGridViewTextBoxColumn yearColumn;
    private DataGridViewTextBoxColumn copiesColumn;
    private DataGridViewTextBoxColumn availableColumn;
    private BindingSource booksBindingSource;
    private Label summaryLabel;
    private DataGridView copiesGrid;
    private DataGridViewTextBoxColumn inventoryCodeColumn;
    private DataGridViewTextBoxColumn copyStateColumn;
    private DataGridViewTextBoxColumn copyStatusColumn;
    private DataGridViewTextBoxColumn shelfColumn;
    private DataGridViewTextBoxColumn priceColumn;
    private DataGridViewTextBoxColumn acquisitionColumn;
    private BindingSource copiesBindingSource;
    private Label copiesLabel;
    private System.Windows.Forms.Timer searchTimer;
}
