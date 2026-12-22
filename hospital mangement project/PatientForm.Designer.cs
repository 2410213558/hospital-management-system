namespace hospital_mangement_project;

public partial class PatientForm
{
    private System.ComponentModel.IContainer? components;
    private TextBox patientNameBox = null!;
    private ComboBox genderBox = null!;
    private DateTimePicker birthDatePicker = null!;
    private TextBox phoneBox = null!;
    private DataGridView patientsGrid = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        var headerPanel = new Panel();
        var titleLabel = new Label();
        var subtitleLabel = new Label();
        var entryPanel = new Panel();
        var entryTitle = new Label();
        var nameLabel = new Label();
        var genderLabel = new Label();
        var birthLabel = new Label();
        var phoneLabel = new Label();
        var saveButton = new Button();
        var listTitle = new Label();
        patientNameBox = new TextBox();
        genderBox = new ComboBox();
        birthDatePicker = new DateTimePicker();
        phoneBox = new TextBox();
        patientsGrid = new DataGridView();
        SuspendLayout();

        headerPanel.BackColor = Color.White;
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Height = 88;
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(25, 38, 63);
        titleLabel.Location = new Point(28, 12);
        titleLabel.Text = "Patients";
        subtitleLabel.AutoSize = true;
        subtitleLabel.ForeColor = Color.FromArgb(111, 121, 139);
        subtitleLabel.Location = new Point(31, 51);
        subtitleLabel.Text = "Patient directory and registration";
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(subtitleLabel);

        entryPanel.BackColor = Color.White;
        entryPanel.BorderStyle = BorderStyle.FixedSingle;
        entryPanel.Location = new Point(28, 112);
        entryPanel.Size = new Size(1200, 174);
        entryPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        entryTitle.AutoSize = true;
        entryTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        entryTitle.ForeColor = Color.FromArgb(25, 38, 63);
        entryTitle.Location = new Point(18, 12);
        entryTitle.Text = "Register a patient";
        nameLabel.AutoSize = true;
        nameLabel.ForeColor = Color.FromArgb(25, 38, 63);
        nameLabel.Location = new Point(20, 54);
        nameLabel.Text = "Full name";
        patientNameBox.Location = new Point(20, 80);
        patientNameBox.Size = new Size(240, 30);
        patientNameBox.Name = "patientNameBox";
        genderLabel.AutoSize = true;
        genderLabel.ForeColor = Color.FromArgb(25, 38, 63);
        genderLabel.Location = new Point(286, 54);
        genderLabel.Text = "Gender";
        genderBox.DropDownStyle = ComboBoxStyle.DropDownList;
        genderBox.Items.AddRange(new object[] { "Female", "Male", "Other" });
        genderBox.Location = new Point(286, 80);
        genderBox.Size = new Size(170, 31);
        genderBox.SelectedIndex = 0;
        birthLabel.AutoSize = true;
        birthLabel.ForeColor = Color.FromArgb(25, 38, 63);
        birthLabel.Location = new Point(482, 54);
        birthLabel.Text = "Date of birth";
        birthDatePicker.Location = new Point(482, 80);
        birthDatePicker.Size = new Size(220, 30);
        birthDatePicker.MaxDate = DateTime.Today;
        phoneLabel.AutoSize = true;
        phoneLabel.ForeColor = Color.FromArgb(25, 38, 63);
        phoneLabel.Location = new Point(728, 54);
        phoneLabel.Text = "Phone";
        phoneBox.Location = new Point(728, 80);
        phoneBox.Size = new Size(220, 30);
        phoneBox.Name = "phoneBox";
        saveButton.BackColor = Color.FromArgb(146, 12, 52);
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.FlatAppearance.BorderSize = 0;
        saveButton.ForeColor = Color.White;
        saveButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        saveButton.Location = new Point(974, 76);
        saveButton.Size = new Size(190, 38);
        saveButton.Text = "Save patient";
        saveButton.Click += SavePatient_Click;
        entryPanel.Controls.AddRange(new Control[] { entryTitle, nameLabel, patientNameBox, genderLabel, genderBox, birthLabel, birthDatePicker, phoneLabel, phoneBox, saveButton });

        listTitle.AutoSize = true;
        listTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        listTitle.ForeColor = Color.FromArgb(25, 38, 63);
        listTitle.Location = new Point(28, 308);
        listTitle.Text = "Patient directory";
        patientsGrid.AllowUserToAddRows = false;
        patientsGrid.AllowUserToDeleteRows = false;
        patientsGrid.AllowUserToResizeRows = false;
        patientsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        patientsGrid.BackgroundColor = Color.White;
        patientsGrid.BorderStyle = BorderStyle.FixedSingle;
        patientsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        patientsGrid.EnableHeadersVisualStyles = false;
        patientsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(252, 237, 242);
        patientsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(146, 12, 52);
        patientsGrid.Location = new Point(28, 346);
        patientsGrid.ReadOnly = true;
        patientsGrid.RowHeadersVisible = false;
        patientsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        patientsGrid.Size = new Size(1200, 370);
        patientsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        AutoScaleDimensions = new SizeF(9F, 23F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 246, 250);
        ClientSize = new Size(1260, 760);
        Controls.Add(headerPanel);
        Controls.Add(entryPanel);
        Controls.Add(listTitle);
        Controls.Add(patientsGrid);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(1050, 680);
        Name = "PatientForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Hospital Management System — Patients";
        ResumeLayout(false);
        PerformLayout();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();
        base.Dispose(disposing);
    }
}
