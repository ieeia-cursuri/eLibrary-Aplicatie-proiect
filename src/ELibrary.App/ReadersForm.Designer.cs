namespace ELibrary.App;

partial class ReadersForm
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
        filterPanel = new TableLayoutPanel();
        searchLabel = new Label();
        searchTextBox = new TextBox();
        showInactiveCheckBox = new CheckBox();
        readersGrid = new DataGridView();
        lastNameColumn = new DataGridViewTextBoxColumn();
        firstNameColumn = new DataGridViewTextBoxColumn();
        categoryColumn = new DataGridViewTextBoxColumn();
        emailColumn = new DataGridViewTextBoxColumn();
        phoneColumn = new DataGridViewTextBoxColumn();
        enrollmentColumn = new DataGridViewTextBoxColumn();
        activeColumn = new DataGridViewCheckBoxColumn();
        readersBindingSource = new BindingSource(components);
        buttonsPanel = new FlowLayoutPanel();
        addButton = new Button();
        editButton = new Button();
        cardButton = new Button();
        deleteButton = new Button();
        summaryLabel = new Label();
        searchTimer = new System.Windows.Forms.Timer(components);
        filterPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)readersGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)readersBindingSource).BeginInit();
        buttonsPanel.SuspendLayout();
        SuspendLayout();
        //
        // filterPanel
        //
        filterPanel.ColumnCount = 3;
        filterPanel.ColumnStyles.Add(new ColumnStyle());
        filterPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        filterPanel.ColumnStyles.Add(new ColumnStyle());
        filterPanel.Controls.Add(searchLabel, 0, 0);
        filterPanel.Controls.Add(searchTextBox, 1, 0);
        filterPanel.Controls.Add(showInactiveCheckBox, 2, 0);
        filterPanel.Dock = DockStyle.Top;
        filterPanel.Location = new Point(0, 0);
        filterPanel.Name = "filterPanel";
        filterPanel.Padding = new Padding(6, 8, 6, 4);
        filterPanel.RowCount = 1;
        filterPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        filterPanel.Size = new Size(900, 41);
        filterPanel.TabIndex = 0;
        //
        // searchLabel
        //
        searchLabel.Anchor = AnchorStyles.Left;
        searchLabel.AutoSize = true;
        searchLabel.Name = "searchLabel";
        searchLabel.TabIndex = 0;
        searchLabel.Text = "&Caută după nume:";
        //
        // searchTextBox
        //
        searchTextBox.Dock = DockStyle.Fill;
        searchTextBox.Name = "searchTextBox";
        searchTextBox.PlaceholderText = "nume sau prenume";
        searchTextBox.TabIndex = 1;
        searchTextBox.TextChanged += searchTextBox_TextChanged;
        //
        // showInactiveCheckBox
        //
        showInactiveCheckBox.Anchor = AnchorStyles.Left;
        showInactiveCheckBox.AutoSize = true;
        showInactiveCheckBox.Margin = new Padding(12, 3, 3, 3);
        showInactiveCheckBox.Name = "showInactiveCheckBox";
        showInactiveCheckBox.TabIndex = 2;
        showInactiveCheckBox.Text = "Arată și cititorii &inactivi";
        showInactiveCheckBox.UseVisualStyleBackColor = true;
        showInactiveCheckBox.CheckedChanged += showInactiveCheckBox_CheckedChanged;
        //
        // readersGrid
        //
        readersGrid.AllowUserToAddRows = false;
        readersGrid.AllowUserToDeleteRows = false;
        readersGrid.AutoGenerateColumns = false;
        readersGrid.BackgroundColor = SystemColors.Window;
        readersGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        readersGrid.Columns.AddRange(new DataGridViewColumn[] { lastNameColumn, firstNameColumn, categoryColumn, emailColumn, phoneColumn, enrollmentColumn, activeColumn });
        readersGrid.DataSource = readersBindingSource;
        readersGrid.Dock = DockStyle.Fill;
        readersGrid.MultiSelect = false;
        readersGrid.Name = "readersGrid";
        readersGrid.ReadOnly = true;
        readersGrid.RowHeadersVisible = false;
        readersGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        readersGrid.TabIndex = 1;
        readersGrid.CellDoubleClick += readersGrid_CellDoubleClick;
        readersGrid.CellFormatting += readersGrid_CellFormatting;
        //
        // lastNameColumn
        //
        lastNameColumn.DataPropertyName = "LastName";
        lastNameColumn.HeaderText = "Nume";
        lastNameColumn.Name = "lastNameColumn";
        lastNameColumn.ReadOnly = true;
        lastNameColumn.Width = 130;
        //
        // firstNameColumn
        //
        firstNameColumn.DataPropertyName = "FirstName";
        firstNameColumn.HeaderText = "Prenume";
        firstNameColumn.Name = "firstNameColumn";
        firstNameColumn.ReadOnly = true;
        firstNameColumn.Width = 110;
        //
        // categoryColumn
        //
        categoryColumn.DataPropertyName = "Category";
        categoryColumn.HeaderText = "Categoria";
        categoryColumn.Name = "categoryColumn";
        categoryColumn.ReadOnly = true;
        categoryColumn.Width = 110;
        //
        // emailColumn
        //
        emailColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        emailColumn.DataPropertyName = "Email";
        emailColumn.HeaderText = "E-mail";
        emailColumn.Name = "emailColumn";
        emailColumn.ReadOnly = true;
        //
        // phoneColumn
        //
        phoneColumn.DataPropertyName = "Phone";
        phoneColumn.HeaderText = "Telefon";
        phoneColumn.Name = "phoneColumn";
        phoneColumn.ReadOnly = true;
        phoneColumn.Width = 100;
        //
        // enrollmentColumn
        //
        enrollmentColumn.DataPropertyName = "EnrollmentDate";
        dateStyle.Format = "dd.MM.yyyy";
        enrollmentColumn.DefaultCellStyle = dateStyle;
        enrollmentColumn.HeaderText = "Înscris la";
        enrollmentColumn.Name = "enrollmentColumn";
        enrollmentColumn.ReadOnly = true;
        enrollmentColumn.Width = 85;
        //
        // activeColumn
        //
        activeColumn.DataPropertyName = "IsActive";
        activeColumn.HeaderText = "Activ";
        activeColumn.Name = "activeColumn";
        activeColumn.ReadOnly = true;
        activeColumn.Width = 45;
        //
        // readersBindingSource
        //
        readersBindingSource.CurrentChanged += readersBindingSource_CurrentChanged;
        //
        // buttonsPanel
        //
        buttonsPanel.Controls.Add(addButton);
        buttonsPanel.Controls.Add(editButton);
        buttonsPanel.Controls.Add(cardButton);
        buttonsPanel.Controls.Add(deleteButton);
        buttonsPanel.Controls.Add(summaryLabel);
        buttonsPanel.Dock = DockStyle.Bottom;
        buttonsPanel.Name = "buttonsPanel";
        buttonsPanel.Padding = new Padding(6);
        buttonsPanel.Size = new Size(900, 46);
        buttonsPanel.TabIndex = 2;
        //
        // addButton
        //
        addButton.Name = "addButton";
        addButton.Size = new Size(100, 28);
        addButton.TabIndex = 0;
        addButton.Text = "&Adaugă...";
        addButton.UseVisualStyleBackColor = true;
        addButton.Click += addButton_Click;
        //
        // editButton
        //
        editButton.Name = "editButton";
        editButton.Size = new Size(100, 28);
        editButton.TabIndex = 1;
        editButton.Text = "&Modifică...";
        editButton.UseVisualStyleBackColor = true;
        editButton.Click += editButton_Click;
        // 
        // cardButton
        // 
        cardButton.Name = "cardButton";
        cardButton.Size = new Size(100, 28);
        cardButton.TabIndex = 2;
        cardButton.Text = "&Fișa...";
        cardButton.UseVisualStyleBackColor = true;
        cardButton.Click += cardButton_Click;
        //
        // deleteButton
        //
        deleteButton.Name = "deleteButton";
        deleteButton.Size = new Size(100, 28);
        deleteButton.TabIndex = 3;
        deleteButton.Text = "Ș&terge";
        deleteButton.UseVisualStyleBackColor = true;
        deleteButton.Click += deleteButton_Click;
        //
        // summaryLabel
        //
        summaryLabel.Anchor = AnchorStyles.Left;
        summaryLabel.AutoSize = true;
        summaryLabel.Margin = new Padding(16, 0, 3, 0);
        summaryLabel.Name = "summaryLabel";
        summaryLabel.TabIndex = 4;
        //
        // searchTimer
        //
        searchTimer.Interval = 300;
        searchTimer.Tick += searchTimer_Tick;
        //
        // ReadersForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 560);
        Controls.Add(readersGrid);
        Controls.Add(buttonsPanel);
        Controls.Add(filterPanel);
        MinimumSize = new Size(640, 400);
        Name = "ReadersForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Cititori";
        Load += ReadersForm_Load;
        filterPanel.ResumeLayout(false);
        filterPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)readersGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)readersBindingSource).EndInit();
        buttonsPanel.ResumeLayout(false);
        buttonsPanel.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel filterPanel;
    private Label searchLabel;
    private TextBox searchTextBox;
    private CheckBox showInactiveCheckBox;
    private DataGridView readersGrid;
    private DataGridViewTextBoxColumn lastNameColumn;
    private DataGridViewTextBoxColumn firstNameColumn;
    private DataGridViewTextBoxColumn categoryColumn;
    private DataGridViewTextBoxColumn emailColumn;
    private DataGridViewTextBoxColumn phoneColumn;
    private DataGridViewTextBoxColumn enrollmentColumn;
    private DataGridViewCheckBoxColumn activeColumn;
    private BindingSource readersBindingSource;
    private FlowLayoutPanel buttonsPanel;
    private Button addButton;
    private Button editButton;
    private Button cardButton;
    private Button deleteButton;
    private Label summaryLabel;
    private System.Windows.Forms.Timer searchTimer;
}
