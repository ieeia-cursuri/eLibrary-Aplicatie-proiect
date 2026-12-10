namespace ELibrary.App;

partial class LoginForm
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
        titleLabel = new Label();
        fieldsPanel = new TableLayoutPanel();
        userNameLabel = new Label();
        userNameTextBox = new TextBox();
        passwordLabel = new Label();
        passwordTextBox = new TextBox();
        capsLockLabel = new Label();
        messageLabel = new Label();
        signInButton = new Button();
        cancelButton = new Button();
        fieldsPanel.SuspendLayout();
        SuspendLayout();
        //
        // titleLabel
        //
        titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(31, 56, 100);
        titleLabel.Location = new Point(20, 16);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(340, 32);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Biblioteca universitară";
        //
        // fieldsPanel
        //
        fieldsPanel.ColumnCount = 2;
        fieldsPanel.ColumnStyles.Add(new ColumnStyle());
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        fieldsPanel.Controls.Add(userNameLabel, 0, 0);
        fieldsPanel.Controls.Add(userNameTextBox, 1, 0);
        fieldsPanel.Controls.Add(passwordLabel, 0, 1);
        fieldsPanel.Controls.Add(passwordTextBox, 1, 1);
        fieldsPanel.Controls.Add(capsLockLabel, 1, 2);
        fieldsPanel.Location = new Point(20, 60);
        fieldsPanel.Name = "fieldsPanel";
        fieldsPanel.RowCount = 3;
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        fieldsPanel.Size = new Size(340, 84);
        fieldsPanel.TabIndex = 1;
        //
        // userNameLabel
        //
        userNameLabel.Anchor = AnchorStyles.Left;
        userNameLabel.AutoSize = true;
        userNameLabel.Name = "userNameLabel";
        userNameLabel.TabIndex = 0;
        userNameLabel.Text = "&Utilizator:";
        //
        // userNameTextBox
        //
        userNameTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        userNameTextBox.MaxLength = 30;
        userNameTextBox.Name = "userNameTextBox";
        userNameTextBox.PlaceholderText = "de exemplu, laura.avram";
        userNameTextBox.TabIndex = 1;
        //
        // passwordLabel
        //
        passwordLabel.Anchor = AnchorStyles.Left;
        passwordLabel.AutoSize = true;
        passwordLabel.Name = "passwordLabel";
        passwordLabel.TabIndex = 2;
        passwordLabel.Text = "&Parola:";
        //
        // passwordTextBox
        //
        passwordTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        passwordTextBox.Name = "passwordTextBox";
        passwordTextBox.TabIndex = 3;
        passwordTextBox.UseSystemPasswordChar = true;
        passwordTextBox.Enter += passwordTextBox_Enter;
        passwordTextBox.KeyUp += passwordTextBox_KeyUp;
        //
        // capsLockLabel
        //
        capsLockLabel.AutoSize = true;
        capsLockLabel.ForeColor = Color.DarkOrange;
        capsLockLabel.Name = "capsLockLabel";
        capsLockLabel.TabIndex = 4;
        capsLockLabel.Text = "Caps Lock este activat.";
        capsLockLabel.Visible = false;
        //
        // messageLabel
        //
        messageLabel.Location = new Point(20, 150);
        messageLabel.Name = "messageLabel";
        messageLabel.Size = new Size(340, 40);
        messageLabel.TabIndex = 2;
        //
        // signInButton
        //
        signInButton.Location = new Point(144, 196);
        signInButton.Name = "signInButton";
        signInButton.Size = new Size(110, 28);
        signInButton.TabIndex = 3;
        signInButton.Text = "&Autentificare";
        signInButton.UseVisualStyleBackColor = true;
        signInButton.Click += signInButton_Click;
        //
        // cancelButton
        //
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(260, 196);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(100, 28);
        cancelButton.TabIndex = 4;
        cancelButton.Text = "Renunță";
        cancelButton.UseVisualStyleBackColor = true;
        //
        // LoginForm
        //
        AcceptButton = signInButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(380, 240);
        Controls.Add(titleLabel);
        Controls.Add(fieldsPanel);
        Controls.Add(messageLabel);
        Controls.Add(signInButton);
        Controls.Add(cancelButton);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "eLibrary – autentificare";
        FormClosing += LoginForm_FormClosing;
        fieldsPanel.ResumeLayout(false);
        fieldsPanel.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Label titleLabel;
    private TableLayoutPanel fieldsPanel;
    private Label userNameLabel;
    private TextBox userNameTextBox;
    private Label passwordLabel;
    private TextBox passwordTextBox;
    private Label capsLockLabel;
    private Label messageLabel;
    private Button signInButton;
    private Button cancelButton;
}
