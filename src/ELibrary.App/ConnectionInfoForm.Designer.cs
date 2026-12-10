namespace ELibrary.App;

partial class ConnectionInfoForm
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
        infoListView = new ListView();
        nameColumn = new ColumnHeader();
        valueColumn = new ColumnHeader();
        buttonPanel = new FlowLayoutPanel();
        closeButton = new Button();
        retryButton = new Button();
        buttonPanel.SuspendLayout();
        SuspendLayout();
        // 
        // infoListView
        // 
        infoListView.Columns.AddRange(new ColumnHeader[] { nameColumn, valueColumn });
        infoListView.Dock = DockStyle.Fill;
        infoListView.FullRowSelect = true;
        infoListView.GridLines = true;
        infoListView.Location = new Point(0, 0);
        infoListView.Name = "infoListView";
        infoListView.Size = new Size(784, 222);
        infoListView.TabIndex = 0;
        infoListView.UseCompatibleStateImageBehavior = false;
        infoListView.View = View.Details;
        // 
        // nameColumn
        // 
        nameColumn.Text = "Proprietate";
        nameColumn.Width = 150;
        // 
        // valueColumn
        // 
        valueColumn.Text = "Valoare";
        valueColumn.Width = 610;
        // 
        // buttonPanel
        // 
        buttonPanel.Controls.Add(closeButton);
        buttonPanel.Controls.Add(retryButton);
        buttonPanel.Dock = DockStyle.Bottom;
        buttonPanel.FlowDirection = FlowDirection.RightToLeft;
        buttonPanel.Location = new Point(0, 222);
        buttonPanel.Name = "buttonPanel";
        buttonPanel.Padding = new Padding(6);
        buttonPanel.Size = new Size(784, 44);
        buttonPanel.TabIndex = 1;
        // 
        // closeButton
        // 
        closeButton.DialogResult = DialogResult.Cancel;
        closeButton.Location = new Point(682, 9);
        closeButton.Name = "closeButton";
        closeButton.Size = new Size(90, 27);
        closeButton.TabIndex = 1;
        closeButton.Text = "Închide";
        closeButton.UseVisualStyleBackColor = true;
        // 
        // retryButton
        // 
        retryButton.Location = new Point(546, 9);
        retryButton.Name = "retryButton";
        retryButton.Size = new Size(130, 27);
        retryButton.TabIndex = 0;
        retryButton.Text = "&Testează din nou";
        retryButton.UseVisualStyleBackColor = true;
        retryButton.Click += retryButton_Click;
        // 
        // ConnectionInfoForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = closeButton;
        ClientSize = new Size(784, 266);
        Controls.Add(infoListView);
        Controls.Add(buttonPanel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ConnectionInfoForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Despre conexiune";
        Load += ConnectionInfoForm_Load;
        buttonPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private ListView infoListView;
    private ColumnHeader nameColumn;
    private ColumnHeader valueColumn;
    private FlowLayoutPanel buttonPanel;
    private Button closeButton;
    private Button retryButton;
}
