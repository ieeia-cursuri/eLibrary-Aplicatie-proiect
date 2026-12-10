namespace ELibrary.App;

partial class ErrorForm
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
        iconPictureBox = new PictureBox();
        titleLabel = new Label();
        messageLabel = new Label();
        logLinkLabel = new LinkLabel();
        detailsLabel = new Label();
        detailsTextBox = new TextBox();
        continueButton = new Button();
        exitButton = new Button();
        ((System.ComponentModel.ISupportInitialize)iconPictureBox).BeginInit();
        SuspendLayout();
        //
        // iconPictureBox
        //
        iconPictureBox.Location = new Point(16, 16);
        iconPictureBox.Name = "iconPictureBox";
        iconPictureBox.Size = new Size(32, 32);
        iconPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        iconPictureBox.TabIndex = 0;
        iconPictureBox.TabStop = false;
        //
        // titleLabel
        //
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        titleLabel.Location = new Point(60, 14);
        titleLabel.Name = "titleLabel";
        titleLabel.TabIndex = 1;
        titleLabel.Text = "A apărut o eroare neprevăzută.";
        //
        // messageLabel
        //
        messageLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        messageLabel.Location = new Point(60, 40);
        messageLabel.Name = "messageLabel";
        messageLabel.Size = new Size(540, 40);
        messageLabel.TabIndex = 2;
        //
        // logLinkLabel
        //
        logLinkLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        logLinkLabel.Location = new Point(60, 84);
        logLinkLabel.Name = "logLinkLabel";
        logLinkLabel.Size = new Size(540, 36);
        logLinkLabel.TabIndex = 3;
        logLinkLabel.LinkClicked += logLinkLabel_LinkClicked;
        //
        // detailsLabel
        //
        detailsLabel.AutoSize = true;
        detailsLabel.Location = new Point(16, 126);
        detailsLabel.Name = "detailsLabel";
        detailsLabel.TabIndex = 4;
        detailsLabel.Text = "Detalii tehnice (pentru cine repară aplicația):";
        //
        // detailsTextBox
        //
        detailsTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        detailsTextBox.Font = new Font("Consolas", 8.25F);
        detailsTextBox.Location = new Point(16, 146);
        detailsTextBox.Multiline = true;
        detailsTextBox.Name = "detailsTextBox";
        detailsTextBox.ReadOnly = true;
        detailsTextBox.ScrollBars = ScrollBars.Both;
        detailsTextBox.Size = new Size(584, 170);
        detailsTextBox.TabIndex = 5;
        detailsTextBox.WordWrap = false;
        //
        // continueButton
        //
        continueButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        continueButton.DialogResult = DialogResult.OK;
        continueButton.Location = new Point(344, 328);
        continueButton.Name = "continueButton";
        continueButton.Size = new Size(120, 28);
        continueButton.TabIndex = 6;
        continueButton.Text = "&Continuă lucrul";
        continueButton.UseVisualStyleBackColor = true;
        //
        // exitButton
        //
        exitButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        exitButton.DialogResult = DialogResult.Abort;
        exitButton.Location = new Point(470, 328);
        exitButton.Name = "exitButton";
        exitButton.Size = new Size(130, 28);
        exitButton.TabIndex = 7;
        exitButton.Text = "Î&nchide aplicația";
        exitButton.UseVisualStyleBackColor = true;
        //
        // ErrorForm
        //
        AcceptButton = continueButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = continueButton;
        ClientSize = new Size(616, 368);
        Controls.Add(iconPictureBox);
        Controls.Add(titleLabel);
        Controls.Add(messageLabel);
        Controls.Add(logLinkLabel);
        Controls.Add(detailsLabel);
        Controls.Add(detailsTextBox);
        Controls.Add(continueButton);
        Controls.Add(exitButton);
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(480, 320);
        Name = "ErrorForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "eLibrary – eroare";
        ((System.ComponentModel.ISupportInitialize)iconPictureBox).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private PictureBox iconPictureBox;
    private Label titleLabel;
    private Label messageLabel;
    private LinkLabel logLinkLabel;
    private Label detailsLabel;
    private TextBox detailsTextBox;
    private Button continueButton;
    private Button exitButton;
}
