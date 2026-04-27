namespace TaskManager.UI;

/// <summary>
/// Cod generat pentru construcția vizuală a <see cref="MainForm"/>.
/// În mod normal, acest fișier este generat de designer-ul Visual Studio,
/// dar îl scriem manual pentru claritate didactică și pentru a permite
/// folosirea proiectului fără Visual Studio.
/// </summary>
partial class MainForm
{
    /// <summary>
    /// Componenta de gestiune a resurselor non-UI (timere, conexiuni etc.).
    /// </summary>
    private System.ComponentModel.IContainer components = null!;

    // === Controalele formularului ===
    private System.Windows.Forms.MenuStrip menuStrip = null!;
    private System.Windows.Forms.ToolStripMenuItem fileMenu = null!;
    private System.Windows.Forms.ToolStripMenuItem exportCsvMenuItem = null!;
    private System.Windows.Forms.ToolStripMenuItem exitMenuItem = null!;
    private System.Windows.Forms.ToolStripMenuItem viewMenu = null!;
    private System.Windows.Forms.ToolStripMenuItem lightThemeMenuItem = null!;
    private System.Windows.Forms.ToolStripMenuItem darkThemeMenuItem = null!;

    private System.Windows.Forms.Panel topPanel = null!;
    private System.Windows.Forms.Label searchLabel = null!;
    private System.Windows.Forms.TextBox searchTextBox = null!;
    private System.Windows.Forms.Label statusFilterLabel = null!;
    private System.Windows.Forms.ComboBox statusFilterCombo = null!;
    private System.Windows.Forms.Label categoryFilterLabel = null!;
    private System.Windows.Forms.ComboBox categoryFilterCombo = null!;
    private System.Windows.Forms.Label priorityFilterLabel = null!;
    private System.Windows.Forms.ComboBox priorityFilterCombo = null!;
    private System.Windows.Forms.Label sortLabel = null!;
    private System.Windows.Forms.ComboBox sortCombo = null!;
    private System.Windows.Forms.ComboBox sortDirectionCombo = null!;
    private System.Windows.Forms.Button resetFiltersButton = null!;

    private System.Windows.Forms.DataGridView tasksGrid = null!;

    private System.Windows.Forms.Panel bottomPanel = null!;
    private System.Windows.Forms.Button addButton = null!;
    private System.Windows.Forms.Button editButton = null!;
    private System.Windows.Forms.Button deleteButton = null!;
    private System.Windows.Forms.StatusStrip statusStrip = null!;
    private System.Windows.Forms.ToolStripStatusLabel statusLabel = null!;

    private System.Windows.Forms.Timer notificationTimer = null!;

    /// <summary>
    /// Eliberează resursele neadministrate.
    /// </summary>
    /// <param name="disposing"><c>true</c> dacă se eliberează atât resurse administrate cât și ne-administrate.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    /// <summary>
    /// Codul necesar pentru asistarea designer-ului. Construiește controalele
    /// formularului și configurează proprietățile de bază.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        menuStrip = new System.Windows.Forms.MenuStrip();
        fileMenu = new System.Windows.Forms.ToolStripMenuItem();
        exportCsvMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        exitMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        viewMenu = new System.Windows.Forms.ToolStripMenuItem();
        lightThemeMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        darkThemeMenuItem = new System.Windows.Forms.ToolStripMenuItem();

        topPanel = new System.Windows.Forms.Panel();
        searchLabel = new System.Windows.Forms.Label();
        searchTextBox = new System.Windows.Forms.TextBox();
        statusFilterLabel = new System.Windows.Forms.Label();
        statusFilterCombo = new System.Windows.Forms.ComboBox();
        categoryFilterLabel = new System.Windows.Forms.Label();
        categoryFilterCombo = new System.Windows.Forms.ComboBox();
        priorityFilterLabel = new System.Windows.Forms.Label();
        priorityFilterCombo = new System.Windows.Forms.ComboBox();
        sortLabel = new System.Windows.Forms.Label();
        sortCombo = new System.Windows.Forms.ComboBox();
        sortDirectionCombo = new System.Windows.Forms.ComboBox();
        resetFiltersButton = new System.Windows.Forms.Button();

        tasksGrid = new System.Windows.Forms.DataGridView();

        bottomPanel = new System.Windows.Forms.Panel();
        addButton = new System.Windows.Forms.Button();
        editButton = new System.Windows.Forms.Button();
        deleteButton = new System.Windows.Forms.Button();
        statusStrip = new System.Windows.Forms.StatusStrip();
        statusLabel = new System.Windows.Forms.ToolStripStatusLabel();

        notificationTimer = new System.Windows.Forms.Timer(components);

        // === menuStrip ===
        menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { fileMenu, viewMenu });
        menuStrip.Location = new System.Drawing.Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new System.Drawing.Size(1000, 24);
        menuStrip.TabIndex = 0;

        // === fileMenu ===
        fileMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[]
        {
            exportCsvMenuItem,
            new System.Windows.Forms.ToolStripSeparator(),
            exitMenuItem
        });
        fileMenu.Name = "fileMenu";
        fileMenu.Size = new System.Drawing.Size(48, 20);
        fileMenu.Text = "&Fișier";

        exportCsvMenuItem.Name = "exportCsvMenuItem";
        exportCsvMenuItem.Size = new System.Drawing.Size(180, 22);
        exportCsvMenuItem.Text = "Export &CSV...";
        exportCsvMenuItem.Click += ExportCsvMenuItem_Click;

        exitMenuItem.Name = "exitMenuItem";
        exitMenuItem.Size = new System.Drawing.Size(180, 22);
        exitMenuItem.Text = "&Ieșire";
        exitMenuItem.Click += ExitMenuItem_Click;

        // === viewMenu ===
        viewMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[]
        {
            lightThemeMenuItem,
            darkThemeMenuItem
        });
        viewMenu.Name = "viewMenu";
        viewMenu.Size = new System.Drawing.Size(70, 20);
        viewMenu.Text = "&Aspect";

        lightThemeMenuItem.Name = "lightThemeMenuItem";
        lightThemeMenuItem.Size = new System.Drawing.Size(180, 22);
        lightThemeMenuItem.Text = "Temă &deschisă";
        lightThemeMenuItem.Click += LightThemeMenuItem_Click;

        darkThemeMenuItem.Name = "darkThemeMenuItem";
        darkThemeMenuItem.Size = new System.Drawing.Size(180, 22);
        darkThemeMenuItem.Text = "Temă &întunecată";
        darkThemeMenuItem.Click += DarkThemeMenuItem_Click;

        // === topPanel ===
        // Aspect: două rânduri de filtre, fiecare cu Label + câmp.
        // Folosim margini generoase între Label și câmpul corespondent
        // pentru ca textul cu diacritice să nu se suprapună peste control.
        topPanel.Dock = System.Windows.Forms.DockStyle.Top;
        topPanel.Height = 90;
        topPanel.Padding = new System.Windows.Forms.Padding(10);
        topPanel.Controls.Add(searchLabel);
        topPanel.Controls.Add(searchTextBox);
        topPanel.Controls.Add(statusFilterLabel);
        topPanel.Controls.Add(statusFilterCombo);
        topPanel.Controls.Add(categoryFilterLabel);
        topPanel.Controls.Add(categoryFilterCombo);
        topPanel.Controls.Add(priorityFilterLabel);
        topPanel.Controls.Add(priorityFilterCombo);
        topPanel.Controls.Add(sortLabel);
        topPanel.Controls.Add(sortCombo);
        topPanel.Controls.Add(sortDirectionCombo);
        topPanel.Controls.Add(resetFiltersButton);

        // ----- Rând 1 (y=14): Căutare + Stare + Categorie + Prioritate -----
        searchLabel.Text = "Căutare:";
        searchLabel.Location = new System.Drawing.Point(12, 17);
        searchLabel.AutoSize = true;
        searchLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        searchTextBox.Location = new System.Drawing.Point(90, 14);
        searchTextBox.Size = new System.Drawing.Size(220, 23);
        searchTextBox.PlaceholderText = "titlu sau descriere...";
        searchTextBox.TextChanged += FilterChanged;

        statusFilterLabel.Text = "Stare:";
        statusFilterLabel.Location = new System.Drawing.Point(330, 17);
        statusFilterLabel.AutoSize = true;
        statusFilterLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        statusFilterCombo.Location = new System.Drawing.Point(390, 14);
        statusFilterCombo.Size = new System.Drawing.Size(150, 23);
        statusFilterCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        statusFilterCombo.SelectedIndexChanged += FilterChanged;

        categoryFilterLabel.Text = "Categorie:";
        categoryFilterLabel.Location = new System.Drawing.Point(560, 17);
        categoryFilterLabel.AutoSize = true;
        categoryFilterLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        categoryFilterCombo.Location = new System.Drawing.Point(640, 14);
        categoryFilterCombo.Size = new System.Drawing.Size(150, 23);
        categoryFilterCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        categoryFilterCombo.SelectedIndexChanged += FilterChanged;

        priorityFilterLabel.Text = "Prioritate:";
        priorityFilterLabel.Location = new System.Drawing.Point(810, 17);
        priorityFilterLabel.AutoSize = true;
        priorityFilterLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        priorityFilterCombo.Location = new System.Drawing.Point(890, 14);
        priorityFilterCombo.Size = new System.Drawing.Size(150, 23);
        priorityFilterCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        priorityFilterCombo.SelectedIndexChanged += FilterChanged;

        // ----- Rând 2 (y=52): Sortare + Direcție + Resetare -----
        sortLabel.Text = "Sortare:";
        sortLabel.Location = new System.Drawing.Point(12, 55);
        sortLabel.AutoSize = true;
        sortLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        sortCombo.Location = new System.Drawing.Point(90, 52);
        sortCombo.Size = new System.Drawing.Size(220, 23);
        sortCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        sortCombo.SelectedIndexChanged += FilterChanged;

        sortDirectionCombo.Location = new System.Drawing.Point(330, 52);
        sortDirectionCombo.Size = new System.Drawing.Size(150, 23);
        sortDirectionCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        sortDirectionCombo.SelectedIndexChanged += FilterChanged;

        resetFiltersButton.Text = "Resetare filtre";
        resetFiltersButton.Location = new System.Drawing.Point(500, 51);
        resetFiltersButton.Size = new System.Drawing.Size(150, 26);
        resetFiltersButton.Click += ResetFiltersButton_Click;

        // === tasksGrid ===
        tasksGrid.Dock = System.Windows.Forms.DockStyle.Fill;
        tasksGrid.AllowUserToAddRows = false;
        tasksGrid.AllowUserToDeleteRows = false;
        tasksGrid.ReadOnly = true;
        tasksGrid.AutoGenerateColumns = false;
        tasksGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        tasksGrid.MultiSelect = false;
        tasksGrid.RowHeadersVisible = false;
        tasksGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        tasksGrid.CellDoubleClick += TasksGrid_CellDoubleClick;
        tasksGrid.CellFormatting += TasksGrid_CellFormatting;

        // === bottomPanel ===
        bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
        bottomPanel.Height = 56;
        bottomPanel.Padding = new System.Windows.Forms.Padding(10);
        bottomPanel.Controls.Add(addButton);
        bottomPanel.Controls.Add(editButton);
        bottomPanel.Controls.Add(deleteButton);

        addButton.Text = "+ Adăugare";
        addButton.Location = new System.Drawing.Point(12, 13);
        addButton.Size = new System.Drawing.Size(130, 32);
        addButton.Click += AddButton_Click;

        editButton.Text = "Modificare";
        editButton.Location = new System.Drawing.Point(152, 13);
        editButton.Size = new System.Drawing.Size(130, 32);
        editButton.Click += EditButton_Click;

        deleteButton.Text = "Ștergere";
        deleteButton.Location = new System.Drawing.Point(292, 13);
        deleteButton.Size = new System.Drawing.Size(130, 32);
        deleteButton.Click += DeleteButton_Click;

        // === statusStrip ===
        statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { statusLabel });
        statusStrip.Dock = System.Windows.Forms.DockStyle.Bottom;
        statusLabel.Text = "Gata";
        statusLabel.Spring = true;
        statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // === notificationTimer ===
        // Verifică sarcinile cu termen ce se apropie odată la 5 minute (300 000 ms).
        notificationTimer.Interval = 300000;
        notificationTimer.Tick += NotificationTimer_Tick;

        // === MainForm ===
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(1080, 640);
        MinimumSize = new System.Drawing.Size(900, 500);
        Controls.Add(tasksGrid);
        Controls.Add(bottomPanel);
        Controls.Add(statusStrip);
        Controls.Add(topPanel);
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        Text = "Manager de sarcini personale";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        FormClosing += MainForm_FormClosing;
        Load += MainForm_Load;
    }
}
