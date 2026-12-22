#nullable disable
namespace hospital_mangement_project
{
    partial class OverviewPage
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
            previewsTable = new TableLayoutPanel();
            appointmentsPanel = new Panel();
            recentAppointmentsGrid = new DataGridView();
            appointmentsHeadingLabel = new Label();
            patientsPanel = new Panel();
            recentPatientsGrid = new DataGridView();
            patientsHeadingLabel = new Label();
            alertsPanel = new Panel();
            alertsListBox = new ListBox();
            alertsHeadingLabel = new Label();
            statsTable = new TableLayoutPanel();
            patientsCard = new Panel();
            patientsCaptionLabel = new Label();
            patientsCountLabel = new Label();
            doctorsCard = new Panel();
            doctorsCaptionLabel = new Label();
            doctorsCountLabel = new Label();
            staffCard = new Panel();
            staffCaptionLabel = new Label();
            staffCountLabel = new Label();
            appointmentsCard = new Panel();
            appointmentsCaptionLabel = new Label();
            appointmentsCountLabel = new Label();
            unpaidCard = new Panel();
            unpaidCaptionLabel = new Label();
            unpaidCountLabel = new Label();
            revenueCard = new Panel();
            revenueCaptionLabel = new Label();
            revenueCountLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)recentAppointmentsGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)recentPatientsGrid).BeginInit();
            previewsTable.SuspendLayout();
            appointmentsPanel.SuspendLayout();
            patientsPanel.SuspendLayout();
            alertsPanel.SuspendLayout();
            statsTable.SuspendLayout();
            patientsCard.SuspendLayout();
            doctorsCard.SuspendLayout();
            staffCard.SuspendLayout();
            appointmentsCard.SuspendLayout();
            unpaidCard.SuspendLayout();
            revenueCard.SuspendLayout();
            SuspendLayout();
            // 
            // previewsTable
            // 
            previewsTable.Controls.Add(appointmentsPanel, 0, 0);
            previewsTable.Controls.Add(patientsPanel, 1, 0);
            previewsTable.Controls.Add(alertsPanel, 2, 0);
            previewsTable.ColumnCount = 3;
            previewsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            previewsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            previewsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));
            previewsTable.Dock = DockStyle.Fill;
            previewsTable.RowCount = 1;
            previewsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            previewsTable.Size = new Size(900, 380);
            previewsTable.Name = "previewsTable";
            previewsTable.TabIndex = 0;
            // 
            // appointmentsPanel
            // 
            appointmentsPanel.Controls.Add(recentAppointmentsGrid);
            appointmentsPanel.Controls.Add(appointmentsHeadingLabel);
            appointmentsPanel.Dock = DockStyle.Fill;
            appointmentsPanel.Padding = new Padding(0, 8, 12, 0);
            appointmentsPanel.Size = new Size(300, 300);
            appointmentsPanel.Name = "appointmentsPanel";
            appointmentsPanel.TabIndex = 0;
            // 
            // recentAppointmentsGrid
            // 
            DataGridViewCellStyle recentAppointmentsGridHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle recentAppointmentsGridCellStyle = new DataGridViewCellStyle();
            recentAppointmentsGridHeaderStyle.BackColor = Color.FromArgb(252, 237, 242);
            recentAppointmentsGridHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            recentAppointmentsGridHeaderStyle.ForeColor = Color.FromArgb(146, 12, 52);
            recentAppointmentsGridHeaderStyle.SelectionBackColor = Color.FromArgb(252, 237, 242);
            recentAppointmentsGridHeaderStyle.SelectionForeColor = Color.FromArgb(146, 12, 52);
            recentAppointmentsGridCellStyle.SelectionBackColor = Color.FromArgb(247, 224, 232);
            recentAppointmentsGridCellStyle.SelectionForeColor = Color.FromArgb(25, 38, 63);
            recentAppointmentsGrid.AllowUserToAddRows = false;
            recentAppointmentsGrid.AllowUserToDeleteRows = false;
            recentAppointmentsGrid.AllowUserToResizeRows = false;
            recentAppointmentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            recentAppointmentsGrid.BackgroundColor = Color.White;
            recentAppointmentsGrid.BorderStyle = BorderStyle.FixedSingle;
            recentAppointmentsGrid.ColumnHeadersDefaultCellStyle = recentAppointmentsGridHeaderStyle;
            recentAppointmentsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            recentAppointmentsGrid.DefaultCellStyle = recentAppointmentsGridCellStyle;
            recentAppointmentsGrid.EnableHeadersVisualStyles = false;
            recentAppointmentsGrid.MultiSelect = false;
            recentAppointmentsGrid.ReadOnly = true;
            recentAppointmentsGrid.RowHeadersVisible = false;
            recentAppointmentsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            recentAppointmentsGrid.Size = new Size(900, 400);
            recentAppointmentsGrid.Dock = DockStyle.Fill;
            recentAppointmentsGrid.Name = "recentAppointmentsGrid";
            recentAppointmentsGrid.TabIndex = 0;
            recentAppointmentsGrid.CellFormatting += recentAppointmentsGrid_CellFormatting;
            // 
            // appointmentsHeadingLabel
            // 
            appointmentsHeadingLabel.Dock = DockStyle.Top;
            appointmentsHeadingLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            appointmentsHeadingLabel.ForeColor = Color.FromArgb(25, 38, 63);
            appointmentsHeadingLabel.Size = new Size(300, 34);
            appointmentsHeadingLabel.Text = "Recent appointments";
            appointmentsHeadingLabel.Name = "appointmentsHeadingLabel";
            appointmentsHeadingLabel.TabIndex = 1;
            // 
            // patientsPanel
            // 
            patientsPanel.Controls.Add(recentPatientsGrid);
            patientsPanel.Controls.Add(patientsHeadingLabel);
            patientsPanel.Dock = DockStyle.Fill;
            patientsPanel.Padding = new Padding(0, 8, 12, 0);
            patientsPanel.Size = new Size(300, 300);
            patientsPanel.Name = "patientsPanel";
            patientsPanel.TabIndex = 1;
            // 
            // recentPatientsGrid
            // 
            DataGridViewCellStyle recentPatientsGridHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle recentPatientsGridCellStyle = new DataGridViewCellStyle();
            recentPatientsGridHeaderStyle.BackColor = Color.FromArgb(252, 237, 242);
            recentPatientsGridHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            recentPatientsGridHeaderStyle.ForeColor = Color.FromArgb(146, 12, 52);
            recentPatientsGridHeaderStyle.SelectionBackColor = Color.FromArgb(252, 237, 242);
            recentPatientsGridHeaderStyle.SelectionForeColor = Color.FromArgb(146, 12, 52);
            recentPatientsGridCellStyle.SelectionBackColor = Color.FromArgb(247, 224, 232);
            recentPatientsGridCellStyle.SelectionForeColor = Color.FromArgb(25, 38, 63);
            recentPatientsGrid.AllowUserToAddRows = false;
            recentPatientsGrid.AllowUserToDeleteRows = false;
            recentPatientsGrid.AllowUserToResizeRows = false;
            recentPatientsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            recentPatientsGrid.BackgroundColor = Color.White;
            recentPatientsGrid.BorderStyle = BorderStyle.FixedSingle;
            recentPatientsGrid.ColumnHeadersDefaultCellStyle = recentPatientsGridHeaderStyle;
            recentPatientsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            recentPatientsGrid.DefaultCellStyle = recentPatientsGridCellStyle;
            recentPatientsGrid.EnableHeadersVisualStyles = false;
            recentPatientsGrid.MultiSelect = false;
            recentPatientsGrid.ReadOnly = true;
            recentPatientsGrid.RowHeadersVisible = false;
            recentPatientsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            recentPatientsGrid.Size = new Size(900, 400);
            recentPatientsGrid.Dock = DockStyle.Fill;
            recentPatientsGrid.Name = "recentPatientsGrid";
            recentPatientsGrid.TabIndex = 0;
            recentPatientsGrid.CellFormatting += recentPatientsGrid_CellFormatting;
            // 
            // patientsHeadingLabel
            // 
            patientsHeadingLabel.Dock = DockStyle.Top;
            patientsHeadingLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            patientsHeadingLabel.ForeColor = Color.FromArgb(25, 38, 63);
            patientsHeadingLabel.Size = new Size(300, 34);
            patientsHeadingLabel.Text = "Recent patients";
            patientsHeadingLabel.Name = "patientsHeadingLabel";
            patientsHeadingLabel.TabIndex = 1;
            // 
            // alertsPanel
            // 
            alertsPanel.Controls.Add(alertsListBox);
            alertsPanel.Controls.Add(alertsHeadingLabel);
            alertsPanel.Dock = DockStyle.Fill;
            alertsPanel.Padding = new Padding(0, 8, 12, 0);
            alertsPanel.Size = new Size(300, 300);
            alertsPanel.Name = "alertsPanel";
            alertsPanel.TabIndex = 2;
            // 
            // alertsListBox
            // 
            alertsListBox.BorderStyle = BorderStyle.FixedSingle;
            alertsListBox.Font = new Font("Segoe UI", 10F);
            alertsListBox.IntegralHeight = false;
            alertsListBox.ItemHeight = 23;
            alertsListBox.SelectionMode = SelectionMode.None;
            alertsListBox.Size = new Size(200, 300);
            alertsListBox.Dock = DockStyle.Fill;
            alertsListBox.Name = "alertsListBox";
            alertsListBox.TabIndex = 0;
            // 
            // alertsHeadingLabel
            // 
            alertsHeadingLabel.Dock = DockStyle.Top;
            alertsHeadingLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            alertsHeadingLabel.ForeColor = Color.FromArgb(25, 38, 63);
            alertsHeadingLabel.Size = new Size(300, 34);
            alertsHeadingLabel.Text = "Alerts";
            alertsHeadingLabel.Name = "alertsHeadingLabel";
            alertsHeadingLabel.TabIndex = 1;
            // 
            // statsTable
            // 
            statsTable.Controls.Add(patientsCard, 0, 0);
            statsTable.Controls.Add(doctorsCard, 1, 0);
            statsTable.Controls.Add(staffCard, 2, 0);
            statsTable.Controls.Add(appointmentsCard, 3, 0);
            statsTable.Controls.Add(unpaidCard, 4, 0);
            statsTable.Controls.Add(revenueCard, 5, 0);
            statsTable.ColumnCount = 6;
            statsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.67F));
            statsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.67F));
            statsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.67F));
            statsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.67F));
            statsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.67F));
            statsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.67F));
            statsTable.Dock = DockStyle.Top;
            statsTable.Padding = new Padding(0, 4, 0, 10);
            statsTable.RowCount = 1;
            statsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            statsTable.Size = new Size(900, 116);
            statsTable.Name = "statsTable";
            statsTable.TabIndex = 1;
            // 
            // patientsCard
            // 
            patientsCard.Controls.Add(patientsCaptionLabel);
            patientsCard.Controls.Add(patientsCountLabel);
            patientsCard.BackColor = Color.FromArgb(252, 237, 242);
            patientsCard.Dock = DockStyle.Fill;
            patientsCard.Margin = new Padding(0, 0, 12, 0);
            patientsCard.Size = new Size(150, 100);
            patientsCard.Name = "patientsCard";
            patientsCard.TabIndex = 0;
            // 
            // patientsCaptionLabel
            // 
            patientsCaptionLabel.AutoSize = true;
            patientsCaptionLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            patientsCaptionLabel.ForeColor = Color.FromArgb(146, 12, 52);
            patientsCaptionLabel.Location = new Point(14, 14);
            patientsCaptionLabel.Text = "Patients";
            patientsCaptionLabel.Name = "patientsCaptionLabel";
            patientsCaptionLabel.TabIndex = 0;
            // 
            // patientsCountLabel
            // 
            patientsCountLabel.AutoSize = true;
            patientsCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            patientsCountLabel.ForeColor = Color.FromArgb(25, 38, 63);
            patientsCountLabel.Location = new Point(12, 46);
            patientsCountLabel.Text = "—";
            patientsCountLabel.Name = "patientsCountLabel";
            patientsCountLabel.TabIndex = 1;
            // 
            // doctorsCard
            // 
            doctorsCard.Controls.Add(doctorsCaptionLabel);
            doctorsCard.Controls.Add(doctorsCountLabel);
            doctorsCard.BackColor = Color.FromArgb(252, 237, 242);
            doctorsCard.Dock = DockStyle.Fill;
            doctorsCard.Margin = new Padding(0, 0, 12, 0);
            doctorsCard.Size = new Size(150, 100);
            doctorsCard.Name = "doctorsCard";
            doctorsCard.TabIndex = 1;
            // 
            // doctorsCaptionLabel
            // 
            doctorsCaptionLabel.AutoSize = true;
            doctorsCaptionLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            doctorsCaptionLabel.ForeColor = Color.FromArgb(146, 12, 52);
            doctorsCaptionLabel.Location = new Point(14, 14);
            doctorsCaptionLabel.Text = "Doctors";
            doctorsCaptionLabel.Name = "doctorsCaptionLabel";
            doctorsCaptionLabel.TabIndex = 0;
            // 
            // doctorsCountLabel
            // 
            doctorsCountLabel.AutoSize = true;
            doctorsCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            doctorsCountLabel.ForeColor = Color.FromArgb(25, 38, 63);
            doctorsCountLabel.Location = new Point(12, 46);
            doctorsCountLabel.Text = "—";
            doctorsCountLabel.Name = "doctorsCountLabel";
            doctorsCountLabel.TabIndex = 1;
            // 
            // staffCard
            // 
            staffCard.Controls.Add(staffCaptionLabel);
            staffCard.Controls.Add(staffCountLabel);
            staffCard.BackColor = Color.FromArgb(252, 237, 242);
            staffCard.Dock = DockStyle.Fill;
            staffCard.Margin = new Padding(0, 0, 12, 0);
            staffCard.Size = new Size(150, 100);
            staffCard.Name = "staffCard";
            staffCard.TabIndex = 2;
            // 
            // staffCaptionLabel
            // 
            staffCaptionLabel.AutoSize = true;
            staffCaptionLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            staffCaptionLabel.ForeColor = Color.FromArgb(146, 12, 52);
            staffCaptionLabel.Location = new Point(14, 14);
            staffCaptionLabel.Text = "Staff";
            staffCaptionLabel.Name = "staffCaptionLabel";
            staffCaptionLabel.TabIndex = 0;
            // 
            // staffCountLabel
            // 
            staffCountLabel.AutoSize = true;
            staffCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            staffCountLabel.ForeColor = Color.FromArgb(25, 38, 63);
            staffCountLabel.Location = new Point(12, 46);
            staffCountLabel.Text = "—";
            staffCountLabel.Name = "staffCountLabel";
            staffCountLabel.TabIndex = 1;
            // 
            // appointmentsCard
            // 
            appointmentsCard.Controls.Add(appointmentsCaptionLabel);
            appointmentsCard.Controls.Add(appointmentsCountLabel);
            appointmentsCard.BackColor = Color.FromArgb(252, 237, 242);
            appointmentsCard.Dock = DockStyle.Fill;
            appointmentsCard.Margin = new Padding(0, 0, 12, 0);
            appointmentsCard.Size = new Size(150, 100);
            appointmentsCard.Name = "appointmentsCard";
            appointmentsCard.TabIndex = 3;
            // 
            // appointmentsCaptionLabel
            // 
            appointmentsCaptionLabel.AutoSize = true;
            appointmentsCaptionLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            appointmentsCaptionLabel.ForeColor = Color.FromArgb(146, 12, 52);
            appointmentsCaptionLabel.Location = new Point(14, 14);
            appointmentsCaptionLabel.Text = "Appointments";
            appointmentsCaptionLabel.Name = "appointmentsCaptionLabel";
            appointmentsCaptionLabel.TabIndex = 0;
            // 
            // appointmentsCountLabel
            // 
            appointmentsCountLabel.AutoSize = true;
            appointmentsCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            appointmentsCountLabel.ForeColor = Color.FromArgb(25, 38, 63);
            appointmentsCountLabel.Location = new Point(12, 46);
            appointmentsCountLabel.Text = "—";
            appointmentsCountLabel.Name = "appointmentsCountLabel";
            appointmentsCountLabel.TabIndex = 1;
            // 
            // unpaidCard
            // 
            unpaidCard.Controls.Add(unpaidCaptionLabel);
            unpaidCard.Controls.Add(unpaidCountLabel);
            unpaidCard.BackColor = Color.FromArgb(252, 237, 242);
            unpaidCard.Dock = DockStyle.Fill;
            unpaidCard.Margin = new Padding(0, 0, 12, 0);
            unpaidCard.Size = new Size(150, 100);
            unpaidCard.Name = "unpaidCard";
            unpaidCard.TabIndex = 4;
            // 
            // unpaidCaptionLabel
            // 
            unpaidCaptionLabel.AutoSize = true;
            unpaidCaptionLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            unpaidCaptionLabel.ForeColor = Color.FromArgb(146, 12, 52);
            unpaidCaptionLabel.Location = new Point(14, 14);
            unpaidCaptionLabel.Text = "Unpaid bills";
            unpaidCaptionLabel.Name = "unpaidCaptionLabel";
            unpaidCaptionLabel.TabIndex = 0;
            // 
            // unpaidCountLabel
            // 
            unpaidCountLabel.AutoSize = true;
            unpaidCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            unpaidCountLabel.ForeColor = Color.FromArgb(25, 38, 63);
            unpaidCountLabel.Location = new Point(12, 46);
            unpaidCountLabel.Text = "—";
            unpaidCountLabel.Name = "unpaidCountLabel";
            unpaidCountLabel.TabIndex = 1;
            // 
            // revenueCard
            // 
            revenueCard.Controls.Add(revenueCaptionLabel);
            revenueCard.Controls.Add(revenueCountLabel);
            revenueCard.BackColor = Color.FromArgb(252, 237, 242);
            revenueCard.Dock = DockStyle.Fill;
            revenueCard.Margin = new Padding(0, 0, 12, 0);
            revenueCard.Size = new Size(150, 100);
            revenueCard.Name = "revenueCard";
            revenueCard.TabIndex = 5;
            // 
            // revenueCaptionLabel
            // 
            revenueCaptionLabel.AutoSize = true;
            revenueCaptionLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            revenueCaptionLabel.ForeColor = Color.FromArgb(146, 12, 52);
            revenueCaptionLabel.Location = new Point(14, 14);
            revenueCaptionLabel.Text = "Revenue collected";
            revenueCaptionLabel.Name = "revenueCaptionLabel";
            revenueCaptionLabel.TabIndex = 0;
            // 
            // revenueCountLabel
            // 
            revenueCountLabel.AutoSize = true;
            revenueCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            revenueCountLabel.ForeColor = Color.FromArgb(25, 38, 63);
            revenueCountLabel.Location = new Point(12, 46);
            revenueCountLabel.Text = "—";
            revenueCountLabel.Name = "revenueCountLabel";
            revenueCountLabel.TabIndex = 1;
            // 
            // OverviewPage
            // 
            Controls.Add(previewsTable);
            Controls.Add(statsTable);
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            Size = new Size(900, 500);
            Name = "OverviewPage";
            ((System.ComponentModel.ISupportInitialize)recentAppointmentsGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)recentPatientsGrid).EndInit();
            revenueCard.ResumeLayout(false);
            revenueCard.PerformLayout();
            unpaidCard.ResumeLayout(false);
            unpaidCard.PerformLayout();
            appointmentsCard.ResumeLayout(false);
            appointmentsCard.PerformLayout();
            staffCard.ResumeLayout(false);
            staffCard.PerformLayout();
            doctorsCard.ResumeLayout(false);
            doctorsCard.PerformLayout();
            patientsCard.ResumeLayout(false);
            patientsCard.PerformLayout();
            statsTable.ResumeLayout(false);
            statsTable.PerformLayout();
            alertsPanel.ResumeLayout(false);
            alertsPanel.PerformLayout();
            patientsPanel.ResumeLayout(false);
            patientsPanel.PerformLayout();
            appointmentsPanel.ResumeLayout(false);
            appointmentsPanel.PerformLayout();
            previewsTable.ResumeLayout(false);
            previewsTable.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel previewsTable;
        private Panel appointmentsPanel;
        private DataGridView recentAppointmentsGrid;
        private Label appointmentsHeadingLabel;
        private Panel patientsPanel;
        private DataGridView recentPatientsGrid;
        private Label patientsHeadingLabel;
        private Panel alertsPanel;
        private ListBox alertsListBox;
        private Label alertsHeadingLabel;
        private TableLayoutPanel statsTable;
        private Panel patientsCard;
        private Label patientsCaptionLabel;
        private Label patientsCountLabel;
        private Panel doctorsCard;
        private Label doctorsCaptionLabel;
        private Label doctorsCountLabel;
        private Panel staffCard;
        private Label staffCaptionLabel;
        private Label staffCountLabel;
        private Panel appointmentsCard;
        private Label appointmentsCaptionLabel;
        private Label appointmentsCountLabel;
        private Panel unpaidCard;
        private Label unpaidCaptionLabel;
        private Label unpaidCountLabel;
        private Panel revenueCard;
        private Label revenueCaptionLabel;
        private Label revenueCountLabel;
    }
}
