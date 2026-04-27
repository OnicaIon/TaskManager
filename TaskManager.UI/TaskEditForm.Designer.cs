namespace TaskManager.UI;

/// <summary>
/// Cod generat pentru construcția vizuală a <see cref="TaskEditForm"/>.
/// </summary>
partial class TaskEditForm
{
    private System.ComponentModel.IContainer components = null!;

    private System.Windows.Forms.Label titleLabel = null!;
    private System.Windows.Forms.TextBox titleTextBox = null!;
    private System.Windows.Forms.Label descriptionLabel = null!;
    private System.Windows.Forms.TextBox descriptionTextBox = null!;
    private System.Windows.Forms.CheckBox dueDateEnabledCheck = null!;
    private System.Windows.Forms.Label dueDateLabel = null!;
    private System.Windows.Forms.DateTimePicker dueDatePicker = null!;
    private System.Windows.Forms.Label priorityLabel = null!;
    private System.Windows.Forms.ComboBox priorityCombo = null!;
    private System.Windows.Forms.Label categoryLabel = null!;
    private System.Windows.Forms.ComboBox categoryCombo = null!;
    private System.Windows.Forms.Label statusLabel = null!;
    private System.Windows.Forms.ComboBox statusCombo = null!;
    private System.Windows.Forms.Button okButton = null!;
    private System.Windows.Forms.Button cancelButton = null!;

    /// <summary>
    /// Eliberează resursele neadministrate.
    /// </summary>
    /// <param name="disposing"><c>true</c> pentru eliberarea resurselor administrate.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    /// <summary>
    /// Construiește controalele formularului de editare.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        titleLabel = new System.Windows.Forms.Label();
        titleTextBox = new System.Windows.Forms.TextBox();
        descriptionLabel = new System.Windows.Forms.Label();
        descriptionTextBox = new System.Windows.Forms.TextBox();
        dueDateEnabledCheck = new System.Windows.Forms.CheckBox();
        dueDateLabel = new System.Windows.Forms.Label();
        dueDatePicker = new System.Windows.Forms.DateTimePicker();
        priorityLabel = new System.Windows.Forms.Label();
        priorityCombo = new System.Windows.Forms.ComboBox();
        categoryLabel = new System.Windows.Forms.Label();
        categoryCombo = new System.Windows.Forms.ComboBox();
        statusLabel = new System.Windows.Forms.Label();
        statusCombo = new System.Windows.Forms.ComboBox();
        okButton = new System.Windows.Forms.Button();
        cancelButton = new System.Windows.Forms.Button();

        // === Titlu ===
        titleLabel.Text = "Titlu *:";
        titleLabel.Location = new System.Drawing.Point(15, 18);
        titleLabel.AutoSize = true;
        titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        titleTextBox.Location = new System.Drawing.Point(140, 15);
        titleTextBox.Size = new System.Drawing.Size(420, 23);

        // === Descriere ===
        descriptionLabel.Text = "Descriere:";
        descriptionLabel.Location = new System.Drawing.Point(15, 53);
        descriptionLabel.AutoSize = true;
        descriptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        descriptionTextBox.Location = new System.Drawing.Point(140, 50);
        descriptionTextBox.Size = new System.Drawing.Size(420, 100);
        descriptionTextBox.Multiline = true;
        descriptionTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

        // === Termen ===
        dueDateLabel.Text = "Termen:";
        dueDateLabel.Location = new System.Drawing.Point(15, 173);
        dueDateLabel.AutoSize = true;
        dueDateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        dueDateEnabledCheck.Text = "Are termen";
        dueDateEnabledCheck.Location = new System.Drawing.Point(140, 171);
        dueDateEnabledCheck.AutoSize = true;
        dueDateEnabledCheck.CheckedChanged += DueDateEnabledCheck_CheckedChanged;

        dueDatePicker.Location = new System.Drawing.Point(255, 169);
        dueDatePicker.Size = new System.Drawing.Size(305, 23);
        dueDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        dueDatePicker.CustomFormat = "dd.MM.yyyy HH:mm";
        dueDatePicker.ShowUpDown = false;

        // === Prioritate ===
        priorityLabel.Text = "Prioritate:";
        priorityLabel.Location = new System.Drawing.Point(15, 208);
        priorityLabel.AutoSize = true;
        priorityLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        priorityCombo.Location = new System.Drawing.Point(140, 205);
        priorityCombo.Size = new System.Drawing.Size(200, 23);
        priorityCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        // === Categorie ===
        categoryLabel.Text = "Categorie:";
        categoryLabel.Location = new System.Drawing.Point(15, 240);
        categoryLabel.AutoSize = true;
        categoryLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        categoryCombo.Location = new System.Drawing.Point(140, 237);
        categoryCombo.Size = new System.Drawing.Size(200, 23);
        categoryCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        // === Stare ===
        statusLabel.Text = "Stare:";
        statusLabel.Location = new System.Drawing.Point(15, 272);
        statusLabel.AutoSize = true;
        statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        statusCombo.Location = new System.Drawing.Point(140, 269);
        statusCombo.Size = new System.Drawing.Size(200, 23);
        statusCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        // === Butoane OK / Anulare ===
        okButton.Text = "OK";
        okButton.Location = new System.Drawing.Point(355, 320);
        okButton.Size = new System.Drawing.Size(100, 32);
        okButton.DialogResult = System.Windows.Forms.DialogResult.None;
        okButton.Click += OkButton_Click;

        cancelButton.Text = "Anulare";
        cancelButton.Location = new System.Drawing.Point(460, 320);
        cancelButton.Size = new System.Drawing.Size(100, 32);
        cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;

        // === TaskEditForm ===
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(580, 370);
        Controls.Add(titleLabel);
        Controls.Add(titleTextBox);
        Controls.Add(descriptionLabel);
        Controls.Add(descriptionTextBox);
        Controls.Add(dueDateLabel);
        Controls.Add(dueDateEnabledCheck);
        Controls.Add(dueDatePicker);
        Controls.Add(priorityLabel);
        Controls.Add(priorityCombo);
        Controls.Add(categoryLabel);
        Controls.Add(categoryCombo);
        Controls.Add(statusLabel);
        Controls.Add(statusCombo);
        Controls.Add(okButton);
        Controls.Add(cancelButton);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        AcceptButton = okButton;
        CancelButton = cancelButton;
    }
}
