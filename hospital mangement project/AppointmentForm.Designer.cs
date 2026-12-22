namespace hospital_mangement_project;

public partial class AppointmentForm
{
    private System.ComponentModel.IContainer? components;
    private DataGridView appointmentsGrid = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        var headerPanel = new Panel();
        var titleLabel = new Label();
        var subtitleLabel = new Label();
        var summaryPanel = new Panel();
        var summaryLabel = new Label();
        var listTitle = new Label();
        appointmentsGrid = new DataGridView();
        SuspendLayout();

        headerPanel.BackColor = Color.White;
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Height = 92;
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(25, 38, 63);
        titleLabel.Location = new Point(28, 12);
        titleLabel.Text = "Appointments";
        subtitleLabel.AutoSize = true;
        subtitleLabel.ForeColor = Color.FromArgb(111, 121, 139);
        subtitleLabel.Location = new Point(31, 52);
        subtitleLabel.Text = "Schedule and review patient visits";
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(subtitleLabel);

        summaryPanel.BackColor = Color.FromArgb(252, 237, 242);
        summaryPanel.Location = new Point(28, 116);
        summaryPanel.Size = new Size(1200, 74);
        summaryPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        summaryLabel.AutoSize = true;
        summaryLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        summaryLabel.ForeColor = Color.FromArgb(146, 12, 52);
        summaryLabel.Location = new Point(20, 24);
        summaryLabel.Text = "Appointment schedule  •  Current appointments are loaded from the database";
        summaryPanel.Controls.Add(summaryLabel);

        listTitle.AutoSize = true;
        listTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        listTitle.ForeColor = Color.FromArgb(25, 38, 63);
        listTitle.Location = new Point(28, 216);
        listTitle.Text = "All appointments";
        appointmentsGrid.AllowUserToAddRows = false;
        appointmentsGrid.AllowUserToDeleteRows = false;
        appointmentsGrid.AllowUserToResizeRows = false;
        appointmentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        appointmentsGrid.BackgroundColor = Color.White;
        appointmentsGrid.BorderStyle = BorderStyle.FixedSingle;
        appointmentsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        appointmentsGrid.EnableHeadersVisualStyles = false;
        appointmentsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(252, 237, 242);
        appointmentsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(146, 12, 52);
        appointmentsGrid.Location = new Point(28, 254);
        appointmentsGrid.ReadOnly = true;
        appointmentsGrid.RowHeadersVisible = false;
        appointmentsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        appointmentsGrid.Size = new Size(1200, 462);
        appointmentsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        AutoScaleDimensions = new SizeF(9F, 23F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 246, 250);
        ClientSize = new Size(1260, 760);
        Controls.Add(headerPanel);
        Controls.Add(summaryPanel);
        Controls.Add(listTitle);
        Controls.Add(appointmentsGrid);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(1050, 680);
        Name = "AppointmentForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Hospital Management System — Appointments";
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
