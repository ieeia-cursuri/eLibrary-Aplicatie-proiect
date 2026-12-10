namespace ELibrary.App;

partial class ReaderEditForm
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
        fieldsPanel = new TableLayoutPanel();
        lastNameLabel = new Label();
        lastNameTextBox = new TextBox();
        firstNameLabel = new Label();
        firstNameTextBox = new TextBox();
        emailLabel = new Label();
        emailTextBox = new TextBox();
        phoneLabel = new Label();
        phoneTextBox = new TextBox();
        birthDateLabel = new Label();
        birthDatePicker = new DateTimePicker();
        enrollmentDateLabel = new Label();
        enrollmentDatePicker = new DateTimePicker();
        categoryLabel = new Label();
        categoryComboBox = new ComboBox();
        activeCheckBox = new CheckBox();
        errorsLabel = new Label();
        buttonsPanel = new FlowLayoutPanel();
        cancelButton = new Button();
        saveButton = new Button();
        errorProvider = new ErrorProvider(components);
        fieldsPanel.SuspendLayout();
        buttonsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        //
        // fieldsPanel
        //
        fieldsPanel.ColumnCount = 2;
        fieldsPanel.ColumnStyles.Add(new ColumnStyle());
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        fieldsPanel.Controls.Add(lastNameLabel, 0, 0);
        fieldsPanel.Controls.Add(lastNameTextBox, 1, 0);
        fieldsPanel.Controls.Add(firstNameLabel, 0, 1);
        fieldsPanel.Controls.Add(firstNameTextBox, 1, 1);
        fieldsPanel.Controls.Add(emailLabel, 0, 2);
        fieldsPanel.Controls.Add(emailTextBox, 1, 2);
        fieldsPanel.Controls.Add(phoneLabel, 0, 3);
        fieldsPanel.Controls.Add(phoneTextBox, 1, 3);
        fieldsPanel.Controls.Add(birthDateLabel, 0, 4);
        fieldsPanel.Controls.Add(birthDatePicker, 1, 4);
        fieldsPanel.Controls.Add(enrollmentDateLabel, 0, 5);
        fieldsPanel.Controls.Add(enrollmentDatePicker, 1, 5);
        fieldsPanel.Controls.Add(categoryLabel, 0, 6);
        fieldsPanel.Controls.Add(categoryComboBox, 1, 6);
        fieldsPanel.Controls.Add(activeCheckBox, 1, 7);
        fieldsPanel.Dock = DockStyle.Top;
        fieldsPanel.Location = new Point(0, 0);
        fieldsPanel.Name = "fieldsPanel";
        fieldsPanel.Padding = new Padding(12, 12, 30, 0);
        fieldsPanel.RowCount = 8;
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        fieldsPanel.Size = new Size(464, 268);
        fieldsPanel.TabIndex = 0;
        //
        // lastNameLabel
        //
        lastNameLabel.Anchor = AnchorStyles.Left;
        lastNameLabel.AutoSize = true;
        lastNameLabel.Name = "lastNameLabel";
        lastNameLabel.TabIndex = 0;
        lastNameLabel.Text = "&Nume:";
        //
        // lastNameTextBox
        //
        lastNameTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lastNameTextBox.MaxLength = 50;
        lastNameTextBox.Name = "lastNameTextBox";
        lastNameTextBox.TabIndex = 1;
        //
        // firstNameLabel
        //
        firstNameLabel.Anchor = AnchorStyles.Left;
        firstNameLabel.AutoSize = true;
        firstNameLabel.Name = "firstNameLabel";
        firstNameLabel.TabIndex = 2;
        firstNameLabel.Text = "&Prenume:";
        //
        // firstNameTextBox
        //
        firstNameTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        firstNameTextBox.MaxLength = 50;
        firstNameTextBox.Name = "firstNameTextBox";
        firstNameTextBox.TabIndex = 3;
        //
        // emailLabel
        //
        emailLabel.Anchor = AnchorStyles.Left;
        emailLabel.AutoSize = true;
        emailLabel.Name = "emailLabel";
        emailLabel.TabIndex = 4;
        emailLabel.Text = "&E-mail:";
        //
        // emailTextBox
        //
        emailTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        emailTextBox.MaxLength = 100;
        emailTextBox.Name = "emailTextBox";
        emailTextBox.TabIndex = 5;
        //
        // phoneLabel
        //
        phoneLabel.Anchor = AnchorStyles.Left;
        phoneLabel.AutoSize = true;
        phoneLabel.Name = "phoneLabel";
        phoneLabel.TabIndex = 6;
        phoneLabel.Text = "&Telefon:";
        //
        // phoneTextBox
        //
        phoneTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        phoneTextBox.MaxLength = 20;
        phoneTextBox.Name = "phoneTextBox";
        phoneTextBox.TabIndex = 7;
        //
        // birthDateLabel
        //
        birthDateLabel.Anchor = AnchorStyles.Left;
        birthDateLabel.AutoSize = true;
        birthDateLabel.Name = "birthDateLabel";
        birthDateLabel.TabIndex = 8;
        birthDateLabel.Text = "Data &nașterii:";
        //
        // birthDatePicker
        //
        birthDatePicker.Anchor = AnchorStyles.Left;
        birthDatePicker.CustomFormat = "dd.MM.yyyy";
        birthDatePicker.Format = DateTimePickerFormat.Custom;
        birthDatePicker.Name = "birthDatePicker";
        birthDatePicker.ShowCheckBox = true;
        birthDatePicker.Size = new Size(130, 23);
        birthDatePicker.TabIndex = 9;
        //
        // enrollmentDateLabel
        //
        enrollmentDateLabel.Anchor = AnchorStyles.Left;
        enrollmentDateLabel.AutoSize = true;
        enrollmentDateLabel.Name = "enrollmentDateLabel";
        enrollmentDateLabel.TabIndex = 10;
        enrollmentDateLabel.Text = "Data în&scrierii:";
        //
        // enrollmentDatePicker
        //
        enrollmentDatePicker.Anchor = AnchorStyles.Left;
        enrollmentDatePicker.CustomFormat = "dd.MM.yyyy";
        enrollmentDatePicker.Format = DateTimePickerFormat.Custom;
        enrollmentDatePicker.Name = "enrollmentDatePicker";
        enrollmentDatePicker.Size = new Size(130, 23);
        enrollmentDatePicker.TabIndex = 11;
        //
        // categoryLabel
        //
        categoryLabel.Anchor = AnchorStyles.Left;
        categoryLabel.AutoSize = true;
        categoryLabel.Name = "categoryLabel";
        categoryLabel.TabIndex = 12;
        categoryLabel.Text = "&Categoria:";
        //
        // categoryComboBox
        //
        categoryComboBox.Anchor = AnchorStyles.Left;
        categoryComboBox.DisplayMember = "Name";
        categoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        categoryComboBox.Name = "categoryComboBox";
        categoryComboBox.Size = new Size(180, 23);
        categoryComboBox.TabIndex = 13;
        categoryComboBox.ValueMember = "Id";
        //
        // activeCheckBox
        //
        activeCheckBox.Anchor = AnchorStyles.Left;
        activeCheckBox.AutoSize = true;
        activeCheckBox.Name = "activeCheckBox";
        activeCheckBox.TabIndex = 14;
        activeCheckBox.Text = "Cititor &activ (poate împrumuta)";
        activeCheckBox.UseVisualStyleBackColor = true;
        //
        // errorsLabel
        //
        errorsLabel.Dock = DockStyle.Fill;
        errorsLabel.ForeColor = Color.Firebrick;
        errorsLabel.Location = new Point(0, 268);
        errorsLabel.Name = "errorsLabel";
        errorsLabel.Padding = new Padding(14, 6, 14, 0);
        errorsLabel.Size = new Size(464, 76);
        errorsLabel.TabIndex = 1;
        //
        // buttonsPanel
        //
        buttonsPanel.Controls.Add(cancelButton);
        buttonsPanel.Controls.Add(saveButton);
        buttonsPanel.Dock = DockStyle.Bottom;
        buttonsPanel.FlowDirection = FlowDirection.RightToLeft;
        buttonsPanel.Location = new Point(0, 344);
        buttonsPanel.Name = "buttonsPanel";
        buttonsPanel.Padding = new Padding(8);
        buttonsPanel.Size = new Size(464, 47);
        buttonsPanel.TabIndex = 2;
        //
        // cancelButton
        //
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(90, 28);
        cancelButton.TabIndex = 1;
        cancelButton.Text = "Renunță";
        cancelButton.UseVisualStyleBackColor = true;
        //
        // saveButton
        //
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(90, 28);
        saveButton.TabIndex = 0;
        saveButton.Text = "&Salvează";
        saveButton.UseVisualStyleBackColor = true;
        saveButton.Click += saveButton_Click;
        //
        // errorProvider
        //
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        //
        // ReaderEditForm
        //
        AcceptButton = saveButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(464, 391);
        Controls.Add(errorsLabel);
        Controls.Add(buttonsPanel);
        Controls.Add(fieldsPanel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ReaderEditForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Cititor";
        Load += ReaderEditForm_Load;
        fieldsPanel.ResumeLayout(false);
        fieldsPanel.PerformLayout();
        buttonsPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel fieldsPanel;
    private Label lastNameLabel;
    private TextBox lastNameTextBox;
    private Label firstNameLabel;
    private TextBox firstNameTextBox;
    private Label emailLabel;
    private TextBox emailTextBox;
    private Label phoneLabel;
    private TextBox phoneTextBox;
    private Label birthDateLabel;
    private DateTimePicker birthDatePicker;
    private Label enrollmentDateLabel;
    private DateTimePicker enrollmentDatePicker;
    private Label categoryLabel;
    private ComboBox categoryComboBox;
    private CheckBox activeCheckBox;
    private Label errorsLabel;
    private FlowLayoutPanel buttonsPanel;
    private Button cancelButton;
    private Button saveButton;
    private ErrorProvider errorProvider;
}
