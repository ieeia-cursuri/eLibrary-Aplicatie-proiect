namespace ELibrary.App;

partial class BookEditForm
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
        bookGroup = new GroupBox();
        titleLabel = new Label();
        titleTextBox = new TextBox();
        isbnLabel = new Label();
        isbnTextBox = new TextBox();
        publisherLabel = new Label();
        publisherComboBox = new ComboBox();
        domainLabel = new Label();
        domainComboBox = new ComboBox();
        yearLabel = new Label();
        yearTextBox = new TextBox();
        pagesLabel = new Label();
        pagesTextBox = new TextBox();
        languageLabel = new Label();
        languageComboBox = new ComboBox();
        authorsGroup = new GroupBox();
        availableLabel = new Label();
        availableListBox = new ListBox();
        addAuthorButton = new Button();
        removeAuthorButton = new Button();
        upButton = new Button();
        downButton = new Button();
        selectedLabel = new Label();
        selectedListBox = new ListBox();
        copiesGroup = new GroupBox();
        copiesLabel = new Label();
        copiesNumeric = new NumericUpDown();
        priceLabel = new Label();
        priceNumeric = new NumericUpDown();
        shelfLabel = new Label();
        shelfTextBox = new TextBox();
        acquisitionLabel = new Label();
        acquisitionDatePicker = new DateTimePicker();
        errorsLabel = new Label();
        saveButton = new Button();
        cancelButton = new Button();
        errorProvider = new ErrorProvider(components);
        toolTip = new ToolTip(components);
        bookGroup.SuspendLayout();
        authorsGroup.SuspendLayout();
        copiesGroup.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)copiesNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)priceNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        //
        // bookGroup
        //
        bookGroup.Controls.Add(titleLabel);
        bookGroup.Controls.Add(titleTextBox);
        bookGroup.Controls.Add(isbnLabel);
        bookGroup.Controls.Add(isbnTextBox);
        bookGroup.Controls.Add(publisherLabel);
        bookGroup.Controls.Add(publisherComboBox);
        bookGroup.Controls.Add(domainLabel);
        bookGroup.Controls.Add(domainComboBox);
        bookGroup.Controls.Add(yearLabel);
        bookGroup.Controls.Add(yearTextBox);
        bookGroup.Controls.Add(pagesLabel);
        bookGroup.Controls.Add(pagesTextBox);
        bookGroup.Controls.Add(languageLabel);
        bookGroup.Controls.Add(languageComboBox);
        bookGroup.Location = new Point(12, 12);
        bookGroup.Name = "bookGroup";
        bookGroup.Size = new Size(370, 290);
        bookGroup.TabIndex = 0;
        bookGroup.TabStop = false;
        bookGroup.Text = "Cartea";
        //
        // titleLabel
        //
        titleLabel.AutoSize = true;
        titleLabel.Location = new Point(12, 31);
        titleLabel.Name = "titleLabel";
        titleLabel.TabIndex = 0;
        titleLabel.Text = "&Titlul:";
        //
        // titleTextBox
        //
        titleTextBox.Location = new Point(110, 28);
        titleTextBox.MaxLength = 200;
        titleTextBox.Name = "titleTextBox";
        titleTextBox.Size = new Size(230, 23);
        titleTextBox.TabIndex = 1;
        //
        // isbnLabel
        //
        isbnLabel.AutoSize = true;
        isbnLabel.Location = new Point(12, 67);
        isbnLabel.Name = "isbnLabel";
        isbnLabel.TabIndex = 2;
        isbnLabel.Text = "&ISBN:";
        //
        // isbnTextBox
        //
        isbnTextBox.Location = new Point(110, 64);
        isbnTextBox.MaxLength = 17;
        isbnTextBox.Name = "isbnTextBox";
        isbnTextBox.PlaceholderText = "opțional";
        isbnTextBox.Size = new Size(150, 23);
        isbnTextBox.TabIndex = 3;
        //
        // publisherLabel
        //
        publisherLabel.AutoSize = true;
        publisherLabel.Location = new Point(12, 103);
        publisherLabel.Name = "publisherLabel";
        publisherLabel.TabIndex = 4;
        publisherLabel.Text = "&Editura:";
        //
        // publisherComboBox
        //
        publisherComboBox.DisplayMember = "Name";
        publisherComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        publisherComboBox.Location = new Point(110, 100);
        publisherComboBox.Name = "publisherComboBox";
        publisherComboBox.Size = new Size(230, 23);
        publisherComboBox.TabIndex = 5;
        publisherComboBox.ValueMember = "Id";
        //
        // domainLabel
        //
        domainLabel.AutoSize = true;
        domainLabel.Location = new Point(12, 139);
        domainLabel.Name = "domainLabel";
        domainLabel.TabIndex = 6;
        domainLabel.Text = "&Domeniul:";
        //
        // domainComboBox
        //
        domainComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        domainComboBox.Location = new Point(110, 136);
        domainComboBox.MaxDropDownItems = 14;
        domainComboBox.Name = "domainComboBox";
        domainComboBox.Size = new Size(230, 23);
        domainComboBox.TabIndex = 7;
        //
        // yearLabel
        //
        yearLabel.AutoSize = true;
        yearLabel.Location = new Point(12, 175);
        yearLabel.Name = "yearLabel";
        yearLabel.TabIndex = 8;
        yearLabel.Text = "&Anul apariției:";
        //
        // yearTextBox
        //
        yearTextBox.Location = new Point(110, 172);
        yearTextBox.MaxLength = 4;
        yearTextBox.Name = "yearTextBox";
        yearTextBox.Size = new Size(70, 23);
        yearTextBox.TabIndex = 9;
        //
        // pagesLabel
        //
        pagesLabel.AutoSize = true;
        pagesLabel.Location = new Point(12, 211);
        pagesLabel.Name = "pagesLabel";
        pagesLabel.TabIndex = 10;
        pagesLabel.Text = "&Pagini:";
        //
        // pagesTextBox
        //
        pagesTextBox.Location = new Point(110, 208);
        pagesTextBox.MaxLength = 5;
        pagesTextBox.Name = "pagesTextBox";
        pagesTextBox.Size = new Size(70, 23);
        pagesTextBox.TabIndex = 11;
        //
        // languageLabel
        //
        languageLabel.AutoSize = true;
        languageLabel.Location = new Point(12, 247);
        languageLabel.Name = "languageLabel";
        languageLabel.TabIndex = 12;
        languageLabel.Text = "&Limba:";
        //
        // languageComboBox
        //
        languageComboBox.Items.AddRange(new object[] { "română", "engleză", "franceză", "germană" });
        languageComboBox.Location = new Point(110, 244);
        languageComboBox.MaxLength = 20;
        languageComboBox.Name = "languageComboBox";
        languageComboBox.Size = new Size(150, 23);
        languageComboBox.TabIndex = 13;
        languageComboBox.Text = "română";
        //
        // authorsGroup
        //
        authorsGroup.Controls.Add(availableLabel);
        authorsGroup.Controls.Add(availableListBox);
        authorsGroup.Controls.Add(addAuthorButton);
        authorsGroup.Controls.Add(removeAuthorButton);
        authorsGroup.Controls.Add(upButton);
        authorsGroup.Controls.Add(downButton);
        authorsGroup.Controls.Add(selectedLabel);
        authorsGroup.Controls.Add(selectedListBox);
        authorsGroup.Location = new Point(394, 12);
        authorsGroup.Name = "authorsGroup";
        authorsGroup.Size = new Size(374, 290);
        authorsGroup.TabIndex = 1;
        authorsGroup.TabStop = false;
        authorsGroup.Text = "Autorii, în ordinea de pe copertă";
        //
        // availableLabel
        //
        availableLabel.AutoSize = true;
        availableLabel.Location = new Point(12, 24);
        availableLabel.Name = "availableLabel";
        availableLabel.TabIndex = 0;
        availableLabel.Text = "Toți a&utorii:";
        //
        // availableListBox
        //
        availableListBox.DisplayMember = "FullName";
        availableListBox.IntegralHeight = false;
        availableListBox.Location = new Point(12, 44);
        availableListBox.Name = "availableListBox";
        availableListBox.Size = new Size(145, 232);
        availableListBox.TabIndex = 1;
        availableListBox.DoubleClick += availableListBox_DoubleClick;
        //
        // addAuthorButton
        //
        addAuthorButton.Location = new Point(165, 80);
        addAuthorButton.Name = "addAuthorButton";
        addAuthorButton.Size = new Size(38, 28);
        addAuthorButton.TabIndex = 2;
        addAuthorButton.Text = "→";
        toolTip.SetToolTip(addAuthorButton, "Adaugă autorul selectat");
        addAuthorButton.UseVisualStyleBackColor = true;
        addAuthorButton.Click += addAuthorButton_Click;
        //
        // removeAuthorButton
        //
        removeAuthorButton.Location = new Point(165, 114);
        removeAuthorButton.Name = "removeAuthorButton";
        removeAuthorButton.Size = new Size(38, 28);
        removeAuthorButton.TabIndex = 3;
        removeAuthorButton.Text = "←";
        toolTip.SetToolTip(removeAuthorButton, "Scoate autorul selectat");
        removeAuthorButton.UseVisualStyleBackColor = true;
        removeAuthorButton.Click += removeAuthorButton_Click;
        //
        // upButton
        //
        upButton.Location = new Point(165, 170);
        upButton.Name = "upButton";
        upButton.Size = new Size(38, 28);
        upButton.TabIndex = 4;
        upButton.Text = "↑";
        toolTip.SetToolTip(upButton, "Mută autorul mai sus");
        upButton.UseVisualStyleBackColor = true;
        upButton.Click += upButton_Click;
        //
        // downButton
        //
        downButton.Location = new Point(165, 204);
        downButton.Name = "downButton";
        downButton.Size = new Size(38, 28);
        downButton.TabIndex = 5;
        downButton.Text = "↓";
        toolTip.SetToolTip(downButton, "Mută autorul mai jos");
        downButton.UseVisualStyleBackColor = true;
        downButton.Click += downButton_Click;
        //
        // selectedLabel
        //
        selectedLabel.AutoSize = true;
        selectedLabel.Location = new Point(211, 24);
        selectedLabel.Name = "selectedLabel";
        selectedLabel.TabIndex = 6;
        selectedLabel.Text = "Autorii cărții:";
        //
        // selectedListBox
        //
        selectedListBox.DisplayMember = "FullName";
        selectedListBox.IntegralHeight = false;
        selectedListBox.Location = new Point(211, 44);
        selectedListBox.Name = "selectedListBox";
        selectedListBox.Size = new Size(140, 232);
        selectedListBox.TabIndex = 7;
        //
        // copiesGroup
        //
        copiesGroup.Controls.Add(copiesLabel);
        copiesGroup.Controls.Add(copiesNumeric);
        copiesGroup.Controls.Add(priceLabel);
        copiesGroup.Controls.Add(priceNumeric);
        copiesGroup.Controls.Add(shelfLabel);
        copiesGroup.Controls.Add(shelfTextBox);
        copiesGroup.Controls.Add(acquisitionLabel);
        copiesGroup.Controls.Add(acquisitionDatePicker);
        copiesGroup.Location = new Point(12, 312);
        copiesGroup.Name = "copiesGroup";
        copiesGroup.Size = new Size(756, 68);
        copiesGroup.TabIndex = 2;
        copiesGroup.TabStop = false;
        copiesGroup.Text = "Exemplarele cumpărate";
        //
        // copiesLabel
        //
        copiesLabel.AutoSize = true;
        copiesLabel.Location = new Point(12, 31);
        copiesLabel.Name = "copiesLabel";
        copiesLabel.TabIndex = 0;
        copiesLabel.Text = "&Număr:";
        //
        // copiesNumeric
        //
        copiesNumeric.Location = new Point(70, 28);
        copiesNumeric.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
        copiesNumeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        copiesNumeric.Name = "copiesNumeric";
        copiesNumeric.Size = new Size(55, 23);
        copiesNumeric.TabIndex = 1;
        copiesNumeric.Value = new decimal(new int[] { 1, 0, 0, 0 });
        //
        // priceLabel
        //
        priceLabel.AutoSize = true;
        priceLabel.Location = new Point(150, 31);
        priceLabel.Name = "priceLabel";
        priceLabel.TabIndex = 2;
        priceLabel.Text = "P&rețul (lei):";
        //
        // priceNumeric
        //
        priceNumeric.DecimalPlaces = 2;
        priceNumeric.Location = new Point(228, 28);
        priceNumeric.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        priceNumeric.Name = "priceNumeric";
        priceNumeric.Size = new Size(85, 23);
        priceNumeric.TabIndex = 3;
        priceNumeric.TextAlign = HorizontalAlignment.Right;
        priceNumeric.ThousandsSeparator = true;
        //
        // shelfLabel
        //
        shelfLabel.AutoSize = true;
        shelfLabel.Location = new Point(340, 31);
        shelfLabel.Name = "shelfLabel";
        shelfLabel.TabIndex = 4;
        shelfLabel.Text = "Ra&ftul:";
        //
        // shelfTextBox
        //
        shelfTextBox.CharacterCasing = CharacterCasing.Upper;
        shelfTextBox.Location = new Point(390, 28);
        shelfTextBox.MaxLength = 10;
        shelfTextBox.Name = "shelfTextBox";
        shelfTextBox.Size = new Size(60, 23);
        shelfTextBox.TabIndex = 5;
        //
        // acquisitionLabel
        //
        acquisitionLabel.AutoSize = true;
        acquisitionLabel.Location = new Point(480, 31);
        acquisitionLabel.Name = "acquisitionLabel";
        acquisitionLabel.TabIndex = 6;
        acquisitionLabel.Text = "Data a&chiziției:";
        //
        // acquisitionDatePicker
        //
        acquisitionDatePicker.CustomFormat = "dd.MM.yyyy";
        acquisitionDatePicker.Format = DateTimePickerFormat.Custom;
        acquisitionDatePicker.Location = new Point(580, 28);
        acquisitionDatePicker.Name = "acquisitionDatePicker";
        acquisitionDatePicker.Size = new Size(110, 23);
        acquisitionDatePicker.TabIndex = 7;
        //
        // errorsLabel
        //
        errorsLabel.ForeColor = Color.Firebrick;
        errorsLabel.Location = new Point(14, 390);
        errorsLabel.Name = "errorsLabel";
        errorsLabel.Size = new Size(560, 110);
        errorsLabel.TabIndex = 3;
        //
        // saveButton
        //
        saveButton.Location = new Point(582, 472);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(90, 28);
        saveButton.TabIndex = 4;
        saveButton.Text = "&Salvează";
        saveButton.UseVisualStyleBackColor = true;
        saveButton.Click += saveButton_Click;
        //
        // cancelButton
        //
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(678, 472);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(90, 28);
        cancelButton.TabIndex = 5;
        cancelButton.Text = "Renunță";
        cancelButton.UseVisualStyleBackColor = true;
        //
        // errorProvider
        //
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        //
        // BookEditForm
        //
        AcceptButton = saveButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(780, 512);
        Controls.Add(bookGroup);
        Controls.Add(authorsGroup);
        Controls.Add(copiesGroup);
        Controls.Add(errorsLabel);
        Controls.Add(saveButton);
        Controls.Add(cancelButton);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "BookEditForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Carte nouă";
        Load += BookEditForm_Load;
        bookGroup.ResumeLayout(false);
        bookGroup.PerformLayout();
        authorsGroup.ResumeLayout(false);
        authorsGroup.PerformLayout();
        copiesGroup.ResumeLayout(false);
        copiesGroup.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)copiesNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)priceNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private GroupBox bookGroup;
    private Label titleLabel;
    private TextBox titleTextBox;
    private Label isbnLabel;
    private TextBox isbnTextBox;
    private Label publisherLabel;
    private ComboBox publisherComboBox;
    private Label domainLabel;
    private ComboBox domainComboBox;
    private Label yearLabel;
    private TextBox yearTextBox;
    private Label pagesLabel;
    private TextBox pagesTextBox;
    private Label languageLabel;
    private ComboBox languageComboBox;
    private GroupBox authorsGroup;
    private Label availableLabel;
    private ListBox availableListBox;
    private Button addAuthorButton;
    private Button removeAuthorButton;
    private Button upButton;
    private Button downButton;
    private Label selectedLabel;
    private ListBox selectedListBox;
    private GroupBox copiesGroup;
    private Label copiesLabel;
    private NumericUpDown copiesNumeric;
    private Label priceLabel;
    private NumericUpDown priceNumeric;
    private Label shelfLabel;
    private TextBox shelfTextBox;
    private Label acquisitionLabel;
    private DateTimePicker acquisitionDatePicker;
    private Label errorsLabel;
    private Button saveButton;
    private Button cancelButton;
    private ErrorProvider errorProvider;
    private ToolTip toolTip;
}
