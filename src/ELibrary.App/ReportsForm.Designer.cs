namespace ELibrary.App;

partial class ReportsForm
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
        DataGridViewCellStyle moneyStyle = new DataGridViewCellStyle();
        filterPanel = new TableLayoutPanel();
        periodLabel = new Label();
        periodComboBox = new ComboBox();
        seriesLabel = new Label();
        seriesComboBox = new ComboBox();
        exportButton = new Button();
        splitContainer = new SplitContainer();
        chart = new ELibrary.App.Controls.BarChart();
        reportGrid = new DataGridView();
        monthColumn = new DataGridViewTextBoxColumn();
        loansColumn = new DataGridViewTextBoxColumn();
        readersColumn = new DataGridViewTextBoxColumn();
        lateColumn = new DataGridViewTextBoxColumn();
        issuedColumn = new DataGridViewTextBoxColumn();
        collectedColumn = new DataGridViewTextBoxColumn();
        reportBindingSource = new BindingSource(components);
        summaryLabel = new Label();
        saveFileDialog = new SaveFileDialog();
        filterPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
        splitContainer.Panel1.SuspendLayout();
        splitContainer.Panel2.SuspendLayout();
        splitContainer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)reportGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)reportBindingSource).BeginInit();
        SuspendLayout();
        //
        // filterPanel
        //
        filterPanel.ColumnCount = 5;
        filterPanel.ColumnStyles.Add(new ColumnStyle());
        filterPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        filterPanel.ColumnStyles.Add(new ColumnStyle());
        filterPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
        filterPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        filterPanel.Controls.Add(periodLabel, 0, 0);
        filterPanel.Controls.Add(periodComboBox, 1, 0);
        filterPanel.Controls.Add(seriesLabel, 2, 0);
        filterPanel.Controls.Add(seriesComboBox, 3, 0);
        filterPanel.Controls.Add(exportButton, 4, 0);
        filterPanel.Dock = DockStyle.Top;
        filterPanel.Location = new Point(0, 0);
        filterPanel.Name = "filterPanel";
        filterPanel.Padding = new Padding(6, 8, 6, 4);
        filterPanel.RowCount = 1;
        filterPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        filterPanel.Size = new Size(940, 46);
        filterPanel.TabIndex = 0;
        //
        // periodLabel
        //
        periodLabel.Anchor = AnchorStyles.Left;
        periodLabel.AutoSize = true;
        periodLabel.Name = "periodLabel";
        periodLabel.TabIndex = 0;
        periodLabel.Text = "&Perioada:";
        //
        // periodComboBox
        //
        periodComboBox.Dock = DockStyle.Fill;
        periodComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        periodComboBox.Name = "periodComboBox";
        periodComboBox.TabIndex = 1;
        periodComboBox.SelectionChangeCommitted += periodComboBox_SelectionChangeCommitted;
        //
        // seriesLabel
        //
        seriesLabel.Anchor = AnchorStyles.Left;
        seriesLabel.AutoSize = true;
        seriesLabel.Margin = new Padding(16, 0, 3, 0);
        seriesLabel.Name = "seriesLabel";
        seriesLabel.TabIndex = 2;
        seriesLabel.Text = "&Graficul arată:";
        //
        // seriesComboBox
        //
        seriesComboBox.Dock = DockStyle.Fill;
        seriesComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        seriesComboBox.Name = "seriesComboBox";
        seriesComboBox.TabIndex = 3;
        seriesComboBox.SelectionChangeCommitted += seriesComboBox_SelectionChangeCommitted;
        //
        // exportButton
        //
        exportButton.Anchor = AnchorStyles.Right;
        exportButton.Name = "exportButton";
        exportButton.Size = new Size(120, 28);
        exportButton.TabIndex = 4;
        exportButton.Text = "&Salvează CSV...";
        exportButton.UseVisualStyleBackColor = true;
        exportButton.Click += exportButton_Click;
        //
        // splitContainer
        //
        splitContainer.Dock = DockStyle.Fill;
        splitContainer.Name = "splitContainer";
        splitContainer.Orientation = Orientation.Horizontal;
        //
        // splitContainer.Panel1
        //
        splitContainer.Panel1.Controls.Add(chart);
        //
        // splitContainer.Panel2
        //
        splitContainer.Panel2.Controls.Add(reportGrid);
        splitContainer.Size = new Size(940, 528);
        splitContainer.SplitterDistance = 300;
        splitContainer.TabIndex = 1;
        //
        // chart
        //
        chart.Dock = DockStyle.Fill;
        chart.Name = "chart";
        chart.TabIndex = 0;
        //
        // reportGrid
        //
        reportGrid.AllowUserToAddRows = false;
        reportGrid.AllowUserToDeleteRows = false;
        reportGrid.AutoGenerateColumns = false;
        reportGrid.BackgroundColor = SystemColors.Window;
        reportGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        reportGrid.Columns.AddRange(new DataGridViewColumn[] { monthColumn, loansColumn, readersColumn, lateColumn, issuedColumn, collectedColumn });
        reportGrid.DataSource = reportBindingSource;
        reportGrid.Dock = DockStyle.Fill;
        reportGrid.MultiSelect = false;
        reportGrid.Name = "reportGrid";
        reportGrid.ReadOnly = true;
        reportGrid.RowHeadersVisible = false;
        reportGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        reportGrid.TabIndex = 0;
        reportGrid.CellFormatting += reportGrid_CellFormatting;
        //
        // monthColumn
        //
        monthColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        monthColumn.DataPropertyName = "MonthName";
        monthColumn.HeaderText = "Luna";
        monthColumn.Name = "monthColumn";
        monthColumn.ReadOnly = true;
        //
        // loansColumn
        //
        loansColumn.DataPropertyName = "Loans";
        numberStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        loansColumn.DefaultCellStyle = numberStyle;
        loansColumn.HeaderText = "Împrumuturi";
        loansColumn.Name = "loansColumn";
        loansColumn.ReadOnly = true;
        loansColumn.Width = 110;
        //
        // readersColumn
        //
        readersColumn.DataPropertyName = "Readers";
        readersColumn.DefaultCellStyle = numberStyle;
        readersColumn.HeaderText = "Cititori";
        readersColumn.Name = "readersColumn";
        readersColumn.ReadOnly = true;
        readersColumn.Width = 90;
        //
        // lateColumn
        //
        lateColumn.DataPropertyName = "LateReturns";
        lateColumn.DefaultCellStyle = numberStyle;
        lateColumn.HeaderText = "Returnări întârziate";
        lateColumn.Name = "lateColumn";
        lateColumn.ReadOnly = true;
        lateColumn.Width = 130;
        //
        // issuedColumn
        //
        issuedColumn.DataPropertyName = "PenaltiesIssued";
        moneyStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        moneyStyle.Format = "N2";
        issuedColumn.DefaultCellStyle = moneyStyle;
        issuedColumn.HeaderText = "Penalități emise (lei)";
        issuedColumn.Name = "issuedColumn";
        issuedColumn.ReadOnly = true;
        issuedColumn.Width = 140;
        //
        // collectedColumn
        //
        collectedColumn.DataPropertyName = "PenaltiesCollected";
        collectedColumn.DefaultCellStyle = moneyStyle;
        collectedColumn.HeaderText = "Penalități încasate (lei)";
        collectedColumn.Name = "collectedColumn";
        collectedColumn.ReadOnly = true;
        collectedColumn.Width = 150;
        //
        // summaryLabel
        //
        summaryLabel.BorderStyle = BorderStyle.FixedSingle;
        summaryLabel.Dock = DockStyle.Bottom;
        summaryLabel.Name = "summaryLabel";
        summaryLabel.Padding = new Padding(6, 0, 0, 0);
        summaryLabel.Size = new Size(940, 26);
        summaryLabel.TabIndex = 2;
        summaryLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // saveFileDialog
        //
        saveFileDialog.DefaultExt = "csv";
        saveFileDialog.Filter = "Fișiere CSV (*.csv)|*.csv|Toate fișierele (*.*)|*.*";
        saveFileDialog.Title = "Salvează raportul lunar";
        //
        // ReportsForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(940, 600);
        Controls.Add(splitContainer);
        Controls.Add(summaryLabel);
        Controls.Add(filterPanel);
        MinimumSize = new Size(700, 480);
        Name = "ReportsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Rapoarte – activitatea lunară";
        Load += ReportsForm_Load;
        FormClosed += ReportsForm_FormClosed;
        filterPanel.ResumeLayout(false);
        filterPanel.PerformLayout();
        splitContainer.Panel1.ResumeLayout(false);
        splitContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
        splitContainer.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)reportGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)reportBindingSource).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel filterPanel;
    private Label periodLabel;
    private ComboBox periodComboBox;
    private Label seriesLabel;
    private ComboBox seriesComboBox;
    private Button exportButton;
    private SplitContainer splitContainer;
    private ELibrary.App.Controls.BarChart chart;
    private DataGridView reportGrid;
    private DataGridViewTextBoxColumn monthColumn;
    private DataGridViewTextBoxColumn loansColumn;
    private DataGridViewTextBoxColumn readersColumn;
    private DataGridViewTextBoxColumn lateColumn;
    private DataGridViewTextBoxColumn issuedColumn;
    private DataGridViewTextBoxColumn collectedColumn;
    private BindingSource reportBindingSource;
    private Label summaryLabel;
    private SaveFileDialog saveFileDialog;
}
