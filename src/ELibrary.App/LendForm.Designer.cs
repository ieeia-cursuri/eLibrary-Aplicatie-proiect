namespace ELibrary.App;

partial class LendForm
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
        codeLabel = new Label();
        codeTextBox = new TextBox();
        readerLabel = new Label();
        readerComboBox = new ComboBox();
        statusLabel = new Label();
        librarianLabel = new Label();
        errorLabel = new Label();
        lendButton = new Button();
        cancelButton = new Button();
        SuspendLayout();
        // 
        // codeLabel
        // 
        codeLabel.AutoSize = true;
        codeLabel.Location = new Point(16, 20);
        codeLabel.Name = "codeLabel";
        codeLabel.Size = new Size(98, 15);
        codeLabel.TabIndex = 0;
        codeLabel.Text = "&Codul exemplarului:";
        // 
        // codeTextBox
        // 
        codeTextBox.CharacterCasing = CharacterCasing.Upper;
        codeTextBox.Location = new Point(140, 16);
        codeTextBox.MaxLength = 20;
        codeTextBox.Name = "codeTextBox";
        codeTextBox.PlaceholderText = "BIB-0007";
        codeTextBox.Size = new Size(120, 23);
        codeTextBox.TabIndex = 1;
        // 
        // readerLabel
        // 
        readerLabel.AutoSize = true;
        readerLabel.Location = new Point(16, 56);
        readerLabel.Name = "readerLabel";
        readerLabel.Size = new Size(50, 15);
        readerLabel.TabIndex = 2;
        readerLabel.Text = "C&ititorul:";
        // 
        // readerComboBox
        // 
        readerComboBox.DisplayMember = "FullName";
        readerComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        readerComboBox.Location = new Point(140, 52);
        readerComboBox.MaxDropDownItems = 15;
        readerComboBox.Name = "readerComboBox";
        readerComboBox.Size = new Size(250, 23);
        readerComboBox.TabIndex = 3;
        readerComboBox.SelectionChangeCommitted += readerComboBox_SelectionChangeCommitted;
        // 
        // statusLabel
        // 
        statusLabel.Location = new Point(140, 80);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(290, 20);
        statusLabel.TabIndex = 4;
        // 
        // librarianLabel
        // 
        librarianLabel.AutoSize = true;
        librarianLabel.ForeColor = Color.DimGray;
        librarianLabel.Location = new Point(16, 110);
        librarianLabel.Name = "librarianLabel";
        librarianLabel.Size = new Size(70, 15);
        librarianLabel.TabIndex = 5;
        librarianLabel.Text = "Bibliotecar:";
        // 
        // errorLabel
        // 
        errorLabel.ForeColor = Color.Firebrick;
        errorLabel.Location = new Point(16, 136);
        errorLabel.Name = "errorLabel";
        errorLabel.Size = new Size(414, 36);
        errorLabel.TabIndex = 6;
        // 
        // lendButton
        // 
        lendButton.Location = new Point(244, 180);
        lendButton.Name = "lendButton";
        lendButton.Size = new Size(90, 28);
        lendButton.TabIndex = 7;
        lendButton.Text = "Î&mprumută";
        lendButton.UseVisualStyleBackColor = true;
        lendButton.Click += lendButton_Click;
        // 
        // cancelButton
        // 
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(340, 180);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(90, 28);
        cancelButton.TabIndex = 8;
        cancelButton.Text = "Renunță";
        cancelButton.UseVisualStyleBackColor = true;
        // 
        // LendForm
        // 
        AcceptButton = lendButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(446, 222);
        Controls.Add(codeLabel);
        Controls.Add(codeTextBox);
        Controls.Add(readerLabel);
        Controls.Add(readerComboBox);
        Controls.Add(statusLabel);
        Controls.Add(librarianLabel);
        Controls.Add(errorLabel);
        Controls.Add(lendButton);
        Controls.Add(cancelButton);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LendForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Împrumut nou";
        Load += LendForm_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label codeLabel;
    private TextBox codeTextBox;
    private Label readerLabel;
    private ComboBox readerComboBox;
    private Label statusLabel;
    private Label librarianLabel;
    private Label errorLabel;
    private Button lendButton;
    private Button cancelButton;
}
