namespace ELibrary.App;

partial class ReaderCardForm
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
        DataGridViewCellStyle moneyStyle = new DataGridViewCellStyle();
        nameLabel = new Label();
        infoPanel = new TableLayoutPanel();
        categoryLabel = new Label();
        categoryValue = new Label();
        ratingLabel = new Label();
        ratingValue = new Label();
        emailLabel = new Label();
        emailValue = new Label();
        ratingExplainValue = new Label();
        phoneLabel = new Label();
        phoneValue = new Label();
        loansLabel = new Label();
        loansValue = new Label();
        enrolledLabel = new Label();
        enrolledValue = new Label();
        penaltiesLabel = new Label();
        penaltiesValue = new Label();
        stateLabel = new Label();
        stateValue = new Label();
        canBorrowLabel = new Label();
        canBorrowValue = new Label();
        loanTitleColumn = new DataGridViewTextBoxColumn();
        loanCodeColumn = new DataGridViewTextBoxColumn();
        loanDateColumn = new DataGridViewTextBoxColumn();
        loanDueColumn = new DataGridViewTextBoxColumn();
        loanReturnColumn = new DataGridViewTextBoxColumn();
        loanStatusColumn = new DataGridViewTextBoxColumn();
        penaltyTitleColumn = new DataGridViewTextBoxColumn();
        penaltyAmountColumn = new DataGridViewTextBoxColumn();
        penaltyIssuedColumn = new DataGridViewTextBoxColumn();
        penaltyPaidColumn = new DataGridViewTextBoxColumn();
        penaltyStatusColumn = new DataGridViewTextBoxColumn();
        tabControl = new TabControl();
        loansTab = new TabPage();
        loansGrid = new DataGridView();
        loansBindingSource = new BindingSource(components);
        penaltiesTab = new TabPage();
        penaltiesGrid = new DataGridView();
        penaltiesBindingSource = new BindingSource(components);
        penaltiesPanel = new FlowLayoutPanel();
        payButton = new Button();
        penaltiesTotalLabel = new Label();
        infoPanel.SuspendLayout();
        tabControl.SuspendLayout();
        loansTab.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)loansGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)loansBindingSource).BeginInit();
        penaltiesTab.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)penaltiesGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)penaltiesBindingSource).BeginInit();
        penaltiesPanel.SuspendLayout();
        SuspendLayout();
        // 
        // nameLabel
        // 
        nameLabel.Dock = DockStyle.Top;
        nameLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        nameLabel.ForeColor = Color.FromArgb(31, 56, 100);
        nameLabel.Name = "nameLabel";
        nameLabel.Padding = new Padding(10, 0, 0, 0);
        nameLabel.Size = new Size(860, 44);
        nameLabel.TabIndex = 0;
        nameLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // infoPanel
        // 
        infoPanel.ColumnCount = 4;
        infoPanel.ColumnStyles.Add(new ColumnStyle());
        infoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        infoPanel.ColumnStyles.Add(new ColumnStyle());
        infoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        infoPanel.Controls.Add(categoryLabel, 0, 0);
        infoPanel.Controls.Add(categoryValue, 1, 0);
        infoPanel.Controls.Add(ratingLabel, 2, 0);
        infoPanel.Controls.Add(ratingValue, 3, 0);
        infoPanel.Controls.Add(emailLabel, 0, 1);
        infoPanel.Controls.Add(emailValue, 1, 1);
        infoPanel.Controls.Add(ratingExplainValue, 3, 1);
        infoPanel.Controls.Add(phoneLabel, 0, 2);
        infoPanel.Controls.Add(phoneValue, 1, 2);
        infoPanel.Controls.Add(loansLabel, 2, 2);
        infoPanel.Controls.Add(loansValue, 3, 2);
        infoPanel.Controls.Add(enrolledLabel, 0, 3);
        infoPanel.Controls.Add(enrolledValue, 1, 3);
        infoPanel.Controls.Add(penaltiesLabel, 2, 3);
        infoPanel.Controls.Add(penaltiesValue, 3, 3);
        infoPanel.Controls.Add(stateLabel, 0, 4);
        infoPanel.Controls.Add(stateValue, 1, 4);
        infoPanel.Controls.Add(canBorrowLabel, 2, 4);
        infoPanel.Controls.Add(canBorrowValue, 3, 4);
        infoPanel.Dock = DockStyle.Top;
        infoPanel.Name = "infoPanel";
        infoPanel.Padding = new Padding(10, 0, 10, 8);
        infoPanel.RowCount = 5;
        infoPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        infoPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        infoPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        infoPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        infoPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        infoPanel.Size = new Size(860, 128);
        infoPanel.TabIndex = 1;
        // 
        // categoryLabel
        // 
        categoryLabel.Anchor = AnchorStyles.Left;
        categoryLabel.AutoSize = true;
        categoryLabel.ForeColor = Color.DimGray;
        categoryLabel.Name = "categoryLabel";
        categoryLabel.Text = "Categoria:";
        // 
        // categoryValue
        // 
        categoryValue.Anchor = AnchorStyles.Left;
        categoryValue.AutoSize = true;
        categoryValue.Name = "categoryValue";
        // 
        // ratingLabel
        // 
        ratingLabel.Anchor = AnchorStyles.Left;
        ratingLabel.AutoSize = true;
        ratingLabel.ForeColor = Color.DimGray;
        ratingLabel.Name = "ratingLabel";
        ratingLabel.Text = "Calificativ:";
        // 
        // ratingValue
        // 
        ratingValue.Anchor = AnchorStyles.Left;
        ratingValue.AutoSize = true;
        ratingValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        ratingValue.Name = "ratingValue";
        // 
        // emailLabel
        // 
        emailLabel.Anchor = AnchorStyles.Left;
        emailLabel.AutoSize = true;
        emailLabel.ForeColor = Color.DimGray;
        emailLabel.Name = "emailLabel";
        emailLabel.Text = "E-mail:";
        // 
        // emailValue
        // 
        emailValue.Anchor = AnchorStyles.Left;
        emailValue.AutoSize = true;
        emailValue.Name = "emailValue";
        // 
        // ratingExplainValue
        // 
        ratingExplainValue.Anchor = AnchorStyles.Left;
        ratingExplainValue.AutoSize = true;
        ratingExplainValue.Name = "ratingExplainValue";
        // 
        // phoneLabel
        // 
        phoneLabel.Anchor = AnchorStyles.Left;
        phoneLabel.AutoSize = true;
        phoneLabel.ForeColor = Color.DimGray;
        phoneLabel.Name = "phoneLabel";
        phoneLabel.Text = "Telefon:";
        // 
        // phoneValue
        // 
        phoneValue.Anchor = AnchorStyles.Left;
        phoneValue.AutoSize = true;
        phoneValue.Name = "phoneValue";
        // 
        // loansLabel
        // 
        loansLabel.Anchor = AnchorStyles.Left;
        loansLabel.AutoSize = true;
        loansLabel.ForeColor = Color.DimGray;
        loansLabel.Name = "loansLabel";
        loansLabel.Text = "Împrumuturi în curs:";
        // 
        // loansValue
        // 
        loansValue.Anchor = AnchorStyles.Left;
        loansValue.AutoSize = true;
        loansValue.Name = "loansValue";
        // 
        // enrolledLabel
        // 
        enrolledLabel.Anchor = AnchorStyles.Left;
        enrolledLabel.AutoSize = true;
        enrolledLabel.ForeColor = Color.DimGray;
        enrolledLabel.Name = "enrolledLabel";
        enrolledLabel.Text = "Înscris la:";
        // 
        // enrolledValue
        // 
        enrolledValue.Anchor = AnchorStyles.Left;
        enrolledValue.AutoSize = true;
        enrolledValue.Name = "enrolledValue";
        // 
        // penaltiesLabel
        // 
        penaltiesLabel.Anchor = AnchorStyles.Left;
        penaltiesLabel.AutoSize = true;
        penaltiesLabel.ForeColor = Color.DimGray;
        penaltiesLabel.Name = "penaltiesLabel";
        penaltiesLabel.Text = "Penalități neplătite:";
        // 
        // penaltiesValue
        // 
        penaltiesValue.Anchor = AnchorStyles.Left;
        penaltiesValue.AutoSize = true;
        penaltiesValue.Name = "penaltiesValue";
        // 
        // stateLabel
        // 
        stateLabel.Anchor = AnchorStyles.Left;
        stateLabel.AutoSize = true;
        stateLabel.ForeColor = Color.DimGray;
        stateLabel.Name = "stateLabel";
        stateLabel.Text = "Starea:";
        // 
        // stateValue
        // 
        stateValue.Anchor = AnchorStyles.Left;
        stateValue.AutoSize = true;
        stateValue.Name = "stateValue";
        // 
        // canBorrowLabel
        // 
        canBorrowLabel.Anchor = AnchorStyles.Left;
        canBorrowLabel.AutoSize = true;
        canBorrowLabel.ForeColor = Color.DimGray;
        canBorrowLabel.Name = "canBorrowLabel";
        canBorrowLabel.Text = "Poate împrumuta:";
        // 
        // canBorrowValue
        // 
        canBorrowValue.Anchor = AnchorStyles.Left;
        canBorrowValue.AutoSize = true;
        canBorrowValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        canBorrowValue.Name = "canBorrowValue";
        // 
        // tabControl
        // 
        tabControl.Controls.Add(loansTab);
        tabControl.Controls.Add(penaltiesTab);
        tabControl.Dock = DockStyle.Fill;
        tabControl.Name = "tabControl";
        tabControl.SelectedIndex = 0;
        tabControl.TabIndex = 2;
        // 
        // loansTab
        // 
        loansTab.Controls.Add(loansGrid);
        loansTab.Name = "loansTab";
        loansTab.Padding = new Padding(3);
        loansTab.TabIndex = 0;
        loansTab.Text = "Împrumuturi";
        loansTab.UseVisualStyleBackColor = true;
        // 
        // loansGrid
        // 
        loansGrid.AllowUserToAddRows = false;
        loansGrid.AllowUserToDeleteRows = false;
        loansGrid.AutoGenerateColumns = false;
        loansGrid.BackgroundColor = SystemColors.Window;
        loansGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        loansGrid.Columns.AddRange(new DataGridViewColumn[] { loanTitleColumn, loanCodeColumn, loanDateColumn, loanDueColumn, loanReturnColumn, loanStatusColumn });
        loansGrid.DataSource = loansBindingSource;
        loansGrid.Dock = DockStyle.Fill;
        loansGrid.MultiSelect = false;
        loansGrid.Name = "loansGrid";
        loansGrid.ReadOnly = true;
        loansGrid.RowHeadersVisible = false;
        loansGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        loansGrid.TabIndex = 0;
        loansGrid.CellFormatting += loansGrid_CellFormatting;
        dateStyle.Format = "dd.MM.yyyy";
        moneyStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        moneyStyle.Format = "N2";
        // 
        // loanTitleColumn
        // 
        loanTitleColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        loanTitleColumn.DataPropertyName = "Title";
        loanTitleColumn.HeaderText = "Titlu";
        loanTitleColumn.Name = "loanTitleColumn";
        loanTitleColumn.ReadOnly = true;
        // 
        // loanCodeColumn
        // 
        loanCodeColumn.DataPropertyName = "InventoryCode";
        loanCodeColumn.HeaderText = "Exemplar";
        loanCodeColumn.Name = "loanCodeColumn";
        loanCodeColumn.ReadOnly = true;
        loanCodeColumn.Width = 80;
        // 
        // loanDateColumn
        // 
        loanDateColumn.DataPropertyName = "LoanDate";
        loanDateColumn.DefaultCellStyle = dateStyle;
        loanDateColumn.HeaderText = "Împrumutat";
        loanDateColumn.Name = "loanDateColumn";
        loanDateColumn.ReadOnly = true;
        loanDateColumn.Width = 90;
        // 
        // loanDueColumn
        // 
        loanDueColumn.DataPropertyName = "DueDate";
        loanDueColumn.DefaultCellStyle = dateStyle;
        loanDueColumn.HeaderText = "Scadența";
        loanDueColumn.Name = "loanDueColumn";
        loanDueColumn.ReadOnly = true;
        loanDueColumn.Width = 90;
        // 
        // loanReturnColumn
        // 
        loanReturnColumn.DataPropertyName = "ReturnDate";
        loanReturnColumn.DefaultCellStyle = dateStyle;
        loanReturnColumn.HeaderText = "Returnat";
        loanReturnColumn.Name = "loanReturnColumn";
        loanReturnColumn.ReadOnly = true;
        loanReturnColumn.Width = 90;
        // 
        // loanStatusColumn
        // 
        loanStatusColumn.HeaderText = "Situația";
        loanStatusColumn.Name = "loanStatusColumn";
        loanStatusColumn.ReadOnly = true;
        loanStatusColumn.Width = 210;
        // 
        // penaltyTitleColumn
        // 
        penaltyTitleColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        penaltyTitleColumn.DataPropertyName = "Title";
        penaltyTitleColumn.HeaderText = "Pentru cartea";
        penaltyTitleColumn.Name = "penaltyTitleColumn";
        penaltyTitleColumn.ReadOnly = true;
        // 
        // penaltyAmountColumn
        // 
        penaltyAmountColumn.DataPropertyName = "Amount";
        penaltyAmountColumn.DefaultCellStyle = moneyStyle;
        penaltyAmountColumn.HeaderText = "Suma (lei)";
        penaltyAmountColumn.Name = "penaltyAmountColumn";
        penaltyAmountColumn.ReadOnly = true;
        penaltyAmountColumn.Width = 85;
        // 
        // penaltyIssuedColumn
        // 
        penaltyIssuedColumn.DataPropertyName = "IssueDate";
        penaltyIssuedColumn.DefaultCellStyle = dateStyle;
        penaltyIssuedColumn.HeaderText = "Emisă";
        penaltyIssuedColumn.Name = "penaltyIssuedColumn";
        penaltyIssuedColumn.ReadOnly = true;
        penaltyIssuedColumn.Width = 90;
        // 
        // penaltyPaidColumn
        // 
        penaltyPaidColumn.DataPropertyName = "PaidDate";
        penaltyPaidColumn.DefaultCellStyle = dateStyle;
        penaltyPaidColumn.HeaderText = "Plătită";
        penaltyPaidColumn.Name = "penaltyPaidColumn";
        penaltyPaidColumn.ReadOnly = true;
        penaltyPaidColumn.Width = 90;
        // 
        // penaltyStatusColumn
        // 
        penaltyStatusColumn.DataPropertyName = "StatusText";
        penaltyStatusColumn.HeaderText = "Situația";
        penaltyStatusColumn.Name = "penaltyStatusColumn";
        penaltyStatusColumn.ReadOnly = true;
        penaltyStatusColumn.Width = 100;
        // 
        // penaltiesTab
        // 
        penaltiesTab.Controls.Add(penaltiesGrid);
        penaltiesTab.Controls.Add(penaltiesPanel);
        penaltiesTab.Name = "penaltiesTab";
        penaltiesTab.Padding = new Padding(3);
        penaltiesTab.TabIndex = 1;
        penaltiesTab.Text = "Penalități";
        penaltiesTab.UseVisualStyleBackColor = true;
        // 
        // penaltiesGrid
        // 
        penaltiesGrid.AllowUserToAddRows = false;
        penaltiesGrid.AllowUserToDeleteRows = false;
        penaltiesGrid.AutoGenerateColumns = false;
        penaltiesGrid.BackgroundColor = SystemColors.Window;
        penaltiesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        penaltiesGrid.Columns.AddRange(new DataGridViewColumn[] { penaltyTitleColumn, penaltyAmountColumn, penaltyIssuedColumn, penaltyPaidColumn, penaltyStatusColumn });
        penaltiesGrid.DataSource = penaltiesBindingSource;
        penaltiesGrid.Dock = DockStyle.Fill;
        penaltiesGrid.MultiSelect = false;
        penaltiesGrid.Name = "penaltiesGrid";
        penaltiesGrid.ReadOnly = true;
        penaltiesGrid.RowHeadersVisible = false;
        penaltiesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        penaltiesGrid.TabIndex = 0;
        penaltiesGrid.CellFormatting += penaltiesGrid_CellFormatting;
        // 
        // penaltiesBindingSource
        // 
        penaltiesBindingSource.CurrentChanged += penaltiesBindingSource_CurrentChanged;
        // 
        // penaltiesPanel
        // 
        penaltiesPanel.Controls.Add(payButton);
        penaltiesPanel.Controls.Add(penaltiesTotalLabel);
        penaltiesPanel.Dock = DockStyle.Bottom;
        penaltiesPanel.Name = "penaltiesPanel";
        penaltiesPanel.Padding = new Padding(3);
        penaltiesPanel.Size = new Size(846, 42);
        penaltiesPanel.TabIndex = 1;
        // 
        // payButton
        // 
        payButton.Name = "payButton";
        payButton.Size = new Size(110, 28);
        payButton.TabIndex = 0;
        payButton.Text = "Î&ncasează...";
        payButton.UseVisualStyleBackColor = true;
        payButton.Click += payButton_Click;
        // 
        // penaltiesTotalLabel
        // 
        penaltiesTotalLabel.Anchor = AnchorStyles.Left;
        penaltiesTotalLabel.AutoSize = true;
        penaltiesTotalLabel.Margin = new Padding(16, 0, 3, 0);
        penaltiesTotalLabel.Name = "penaltiesTotalLabel";
        penaltiesTotalLabel.TabIndex = 1;
        // 
        // ReaderCardForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(860, 580);
        Controls.Add(tabControl);
        Controls.Add(infoPanel);
        Controls.Add(nameLabel);
        MinimumSize = new Size(700, 450);
        Name = "ReaderCardForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Fișa cititorului";
        Load += ReaderCardForm_Load;
        infoPanel.ResumeLayout(false);
        infoPanel.PerformLayout();
        tabControl.ResumeLayout(false);
        loansTab.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)loansGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)loansBindingSource).EndInit();
        penaltiesTab.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)penaltiesGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)penaltiesBindingSource).EndInit();
        penaltiesPanel.ResumeLayout(false);
        penaltiesPanel.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Label nameLabel;
    private TableLayoutPanel infoPanel;
    private Label categoryLabel;
    private Label categoryValue;
    private Label ratingLabel;
    private Label ratingValue;
    private Label emailLabel;
    private Label emailValue;
    private Label ratingExplainValue;
    private Label phoneLabel;
    private Label phoneValue;
    private Label loansLabel;
    private Label loansValue;
    private Label enrolledLabel;
    private Label enrolledValue;
    private Label penaltiesLabel;
    private Label penaltiesValue;
    private Label stateLabel;
    private Label stateValue;
    private Label canBorrowLabel;
    private Label canBorrowValue;
    private DataGridViewTextBoxColumn loanTitleColumn;
    private DataGridViewTextBoxColumn loanCodeColumn;
    private DataGridViewTextBoxColumn loanDateColumn;
    private DataGridViewTextBoxColumn loanDueColumn;
    private DataGridViewTextBoxColumn loanReturnColumn;
    private DataGridViewTextBoxColumn loanStatusColumn;
    private DataGridViewTextBoxColumn penaltyTitleColumn;
    private DataGridViewTextBoxColumn penaltyAmountColumn;
    private DataGridViewTextBoxColumn penaltyIssuedColumn;
    private DataGridViewTextBoxColumn penaltyPaidColumn;
    private DataGridViewTextBoxColumn penaltyStatusColumn;
    private TabControl tabControl;
    private TabPage loansTab;
    private DataGridView loansGrid;
    private BindingSource loansBindingSource;
    private TabPage penaltiesTab;
    private DataGridView penaltiesGrid;
    private BindingSource penaltiesBindingSource;
    private FlowLayoutPanel penaltiesPanel;
    private Button payButton;
    private Label penaltiesTotalLabel;
}
