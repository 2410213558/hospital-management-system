namespace hospital_mangement_project;

public partial class MedicalRecordForm
{
    private System.ComponentModel.IContainer? components;
    private DataGridView recordsGrid = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        var headerPanel = new Panel();
        var titleLabel = new Label();
        var subtitleLabel = new Label();
        var privacyPanel = new Panel();
        var privacyLabel = new Label();
        var listTitle = new Label();
        recordsGrid = new DataGridView();
        SuspendLayout();

        headerPanel.BackColor = Color.White;
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Height = 92;
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(25, 38, 63);
        titleLabel.Location = new Point(28, 12);
        titleLabel.Text = "Medical Records";
        subtitleLabel.AutoSize = true;
        subtitleLabel.ForeColor = Color.FromArgb(111, 121, 139);
        subtitleLabel.Location = new Point(31, 52);
        subtitleLabel.Text = "Patient diagnoses, treatment plans, and clinical notes";
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(subtitleLabel);

        privacyPanel.BackColor = Color.FromArgb(252, 237, 242);
        privacyPanel.Location = new Point(28, 116);
        privacyPanel.Size = new Size(1200, 74);
        privacyPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        privacyLabel.AutoSize = true;
        privacyLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        privacyLabel.ForeColor = Color.FromArgb(146, 12, 52);
        privacyLabel.Location = new Point(20, 25);
        privacyLabel.Text = "Confidential patient information — accessible to authorized staff";
        privacyPanel.Controls.Add(privacyLabel);

        listTitle.AutoSize = true;
        listTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        listTitle.ForeColor = Color.FromArgb(25, 38, 63);
        listTitle.Location = new Point(28, 216);
        listTitle.Text = "Patient medical records";
        recordsGrid.AllowUserToAddRows = false;
        recordsGrid.AllowUserToDeleteRows = false;
        recordsGrid.AllowUserToResizeRows = false;
        recordsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        recordsGrid.BackgroundColor = Color.White;
        recordsGrid.BorderStyle = BorderStyle.FixedSingle;
        recordsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        recordsGrid.EnableHeadersVisualStyles = false;
        recordsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(252, 237, 242);
        recordsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(146, 12, 52);
        recordsGrid.Location = new Point(28, 254);
        recordsGrid.ReadOnly = true;
        recordsGrid.RowHeadersVisible = false;
        recordsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        recordsGrid.Size = new Size(1200, 462);
        recordsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        AutoScaleDimensions = new SizeF(9F, 23F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 246, 250);
        ClientSize = new Size(1260, 760);
        Controls.Add(headerPanel);
        Controls.Add(privacyPanel);
        Controls.Add(listTitle);
        Controls.Add(recordsGrid);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(1050, 680);
        Name = "MedicalRecordForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Hospital Management System — Medical Records";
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
