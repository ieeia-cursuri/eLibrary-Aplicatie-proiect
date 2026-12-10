namespace ELibrary.App;

partial class MainForm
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
        menuStrip = new MenuStrip();
        fileMenu = new ToolStripMenuItem();
        exitMenuItem = new ToolStripMenuItem();
        catalogMenu = new ToolStripMenuItem();
        searchCatalogMenuItem = new ToolStripMenuItem();
        readersMenu = new ToolStripMenuItem();
        readersListMenuItem = new ToolStripMenuItem();
        loansMenu = new ToolStripMenuItem();
        currentLoansMenuItem = new ToolStripMenuItem();
        reportsMenu = new ToolStripMenuItem();
        monthlyReportMenuItem = new ToolStripMenuItem();
        helpMenu = new ToolStripMenuItem();
        connectionMenuItem = new ToolStripMenuItem();
        logMenuItem = new ToolStripMenuItem();
        aboutSeparator = new ToolStripSeparator();
        aboutMenuItem = new ToolStripMenuItem();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        userLabel = new ToolStripStatusLabel();
        versionLabel = new ToolStripStatusLabel();
        titleLabel = new Label();
        subtitleLabel = new Label();
        menuStrip.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // menuStrip
        // 
        menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, catalogMenu, readersMenu, loansMenu, reportsMenu, helpMenu });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(884, 24);
        menuStrip.TabIndex = 0;
        // 
        // fileMenu
        // 
        fileMenu.DropDownItems.AddRange(new ToolStripItem[] { exitMenuItem });
        fileMenu.Name = "fileMenu";
        fileMenu.Size = new Size(48, 20);
        fileMenu.Text = "&Fișier";
        // 
        // exitMenuItem
        // 
        exitMenuItem.Name = "exitMenuItem";
        exitMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
        exitMenuItem.Size = new Size(180, 22);
        exitMenuItem.Text = "&Ieșire";
        exitMenuItem.Click += exitMenuItem_Click;
        //
        // catalogMenu
        //
        catalogMenu.DropDownItems.AddRange(new ToolStripItem[] { searchCatalogMenuItem });
        catalogMenu.Name = "catalogMenu";
        catalogMenu.Size = new Size(60, 20);
        catalogMenu.Text = "&Catalog";
        //
        // searchCatalogMenuItem
        //
        searchCatalogMenuItem.Name = "searchCatalogMenuItem";
        searchCatalogMenuItem.ShortcutKeys = Keys.Control | Keys.F;
        searchCatalogMenuItem.Size = new Size(200, 22);
        searchCatalogMenuItem.Text = "&Caută cărți...";
        searchCatalogMenuItem.Click += searchCatalogMenuItem_Click;
        // 
        // readersMenu
        // 
        readersMenu.DropDownItems.AddRange(new ToolStripItem[] { readersListMenuItem });
        readersMenu.Name = "readersMenu";
        readersMenu.Size = new Size(60, 20);
        readersMenu.Text = "C&ititori";
        // 
        // readersListMenuItem
        // 
        readersListMenuItem.Name = "readersListMenuItem";
        readersListMenuItem.ShortcutKeys = Keys.Control | Keys.L;
        readersListMenuItem.Size = new Size(220, 22);
        readersListMenuItem.Text = "&Lista cititorilor...";
        readersListMenuItem.Click += readersListMenuItem_Click;
        // 
        // loansMenu
        // 
        loansMenu.DropDownItems.AddRange(new ToolStripItem[] { currentLoansMenuItem });
        loansMenu.Name = "loansMenu";
        loansMenu.Size = new Size(85, 20);
        loansMenu.Text = "Î&mprumuturi";
        // 
        // currentLoansMenuItem
        // 
        currentLoansMenuItem.Name = "currentLoansMenuItem";
        currentLoansMenuItem.ShortcutKeys = Keys.Control | Keys.I;
        currentLoansMenuItem.Size = new Size(240, 22);
        currentLoansMenuItem.Text = "Împrumuturi în &curs...";
        currentLoansMenuItem.Click += currentLoansMenuItem_Click;
        // 
        // reportsMenu
        // 
        reportsMenu.DropDownItems.AddRange(new ToolStripItem[] { monthlyReportMenuItem });
        reportsMenu.Name = "reportsMenu";
        reportsMenu.Size = new Size(66, 20);
        reportsMenu.Text = "&Rapoarte";
        // 
        // monthlyReportMenuItem
        // 
        monthlyReportMenuItem.Name = "monthlyReportMenuItem";
        monthlyReportMenuItem.ShortcutKeys = Keys.Control | Keys.R;
        monthlyReportMenuItem.Size = new Size(240, 22);
        monthlyReportMenuItem.Text = "Activitatea &lunară...";
        monthlyReportMenuItem.Click += monthlyReportMenuItem_Click;
        // 
        // helpMenu
        // 
        helpMenu.DropDownItems.AddRange(new ToolStripItem[] { connectionMenuItem, logMenuItem, aboutSeparator, aboutMenuItem });
        helpMenu.Name = "helpMenu";
        helpMenu.Size = new Size(56, 20);
        helpMenu.Text = "&Ajutor";
        // 
        // connectionMenuItem
        // 
        connectionMenuItem.Name = "connectionMenuItem";
        connectionMenuItem.Size = new Size(180, 22);
        connectionMenuItem.Text = "Despre &conexiune...";
        connectionMenuItem.Click += connectionMenuItem_Click;
        // 
        // logMenuItem
        // 
        logMenuItem.Name = "logMenuItem";
        logMenuItem.Size = new Size(180, 22);
        logMenuItem.Text = "&Jurnalul aplicației...";
        logMenuItem.Click += logMenuItem_Click;
        // 
        // aboutSeparator
        // 
        aboutSeparator.Name = "aboutSeparator";
        aboutSeparator.Size = new Size(177, 6);
        // 
        // aboutMenuItem
        // 
        aboutMenuItem.Name = "aboutMenuItem";
        aboutMenuItem.Size = new Size(180, 22);
        aboutMenuItem.Text = "&Despre eLibrary...";
        aboutMenuItem.Click += aboutMenuItem_Click;
        // 
        // statusStrip
        // 
        statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel, userLabel, versionLabel });
        statusStrip.Location = new Point(0, 539);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(884, 22);
        statusStrip.TabIndex = 1;
        // 
        // statusLabel
        // 
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(769, 17);
        statusLabel.Spring = true;
        statusLabel.Text = "Gata.";
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // userLabel
        // 
        userLabel.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Right;
        userLabel.Name = "userLabel";
        userLabel.Size = new Size(120, 17);
        userLabel.Text = "utilizator";
        // 
        // versionLabel
        // 
        versionLabel.Name = "versionLabel";
        versionLabel.Size = new Size(100, 17);
        versionLabel.Text = "versiunea";
        // 
        // titleLabel
        // 
        titleLabel.Dock = DockStyle.Top;
        titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(31, 56, 100);
        titleLabel.Location = new Point(0, 24);
        titleLabel.Name = "titleLabel";
        titleLabel.Padding = new Padding(24, 0, 0, 0);
        titleLabel.Size = new Size(884, 90);
        titleLabel.TabIndex = 2;
        titleLabel.Text = "Biblioteca universitară";
        titleLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // subtitleLabel
        // 
        subtitleLabel.Dock = DockStyle.Top;
        subtitleLabel.Font = new Font("Segoe UI", 11F);
        subtitleLabel.ForeColor = Color.DimGray;
        subtitleLabel.Location = new Point(0, 114);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Padding = new Padding(26, 4, 0, 0);
        subtitleLabel.Size = new Size(884, 40);
        subtitleLabel.TabIndex = 3;
        subtitleLabel.Text = "eLibrary – catalog, cititori, împrumuturi și rapoarte";
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(884, 561);
        Controls.Add(subtitleLabel);
        Controls.Add(titleLabel);
        Controls.Add(statusStrip);
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(640, 400);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "eLibrary";
        FormClosing += MainForm_FormClosing;
        Shown += MainForm_Shown;
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip;
    private ToolStripMenuItem fileMenu;
    private ToolStripMenuItem exitMenuItem;
    private ToolStripMenuItem catalogMenu;
    private ToolStripMenuItem searchCatalogMenuItem;
    private ToolStripMenuItem readersMenu;
    private ToolStripMenuItem readersListMenuItem;
    private ToolStripMenuItem loansMenu;
    private ToolStripMenuItem currentLoansMenuItem;
    private ToolStripMenuItem reportsMenu;
    private ToolStripMenuItem monthlyReportMenuItem;
    private ToolStripMenuItem helpMenu;
    private ToolStripMenuItem connectionMenuItem;
    private ToolStripMenuItem logMenuItem;
    private ToolStripSeparator aboutSeparator;
    private ToolStripMenuItem aboutMenuItem;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;
    private ToolStripStatusLabel userLabel;
    private ToolStripStatusLabel versionLabel;
    private Label titleLabel;
    private Label subtitleLabel;
}
