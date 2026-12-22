#nullable disable
namespace hospital_mangement_project
{
    partial class DashboardForm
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
            mainPanel = new Panel();
            contentPanel = new Panel();
            overviewPage = new OverviewPage();
            patientsPage = new PatientsPage();
            doctorsPage = new DoctorsPage();
            appointmentsPage = new AppointmentsPage();
            medicalRecordsPage = new MedicalRecordsPage();
            billingPage = new BillingPage();
            pharmacyPage = new PharmacyPage();
            roomsPage = new RoomsPage();
            staffPage = new StaffPage();
            reportsPage = new ReportsPage();
            usersPage = new UsersPage();
            headerPanel = new Panel();
            pageTitleLabel = new Label();
            welcomeLabel = new Label();
            sidebarPanel = new Panel();
            navFlowPanel = new FlowLayoutPanel();
            overviewSectionLabel = new Label();
            dashboardButton = new Button();
            clinicalSectionLabel = new Label();
            patientsButton = new Button();
            doctorsButton = new Button();
            appointmentsButton = new Button();
            recordsButton = new Button();
            operationsSectionLabel = new Label();
            billingButton = new Button();
            pharmacyButton = new Button();
            roomsButton = new Button();
            staffButton = new Button();
            administrationSectionLabel = new Label();
            reportsButton = new Button();
            usersButton = new Button();
            userLabel = new Label();
            logoutButton = new Button();
            brandLabel = new Label();
            mainPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            sidebarPanel.SuspendLayout();
            navFlowPanel.SuspendLayout();
            SuspendLayout();
            // 
            // mainPanel
            // 
            mainPanel.Controls.Add(contentPanel);
            mainPanel.Controls.Add(headerPanel);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Size = new Size(1040, 800);
            mainPanel.Name = "mainPanel";
            mainPanel.TabIndex = 0;
            // 
            // contentPanel
            // 
            contentPanel.Controls.Add(overviewPage);
            contentPanel.Controls.Add(patientsPage);
            contentPanel.Controls.Add(doctorsPage);
            contentPanel.Controls.Add(appointmentsPage);
            contentPanel.Controls.Add(medicalRecordsPage);
            contentPanel.Controls.Add(billingPage);
            contentPanel.Controls.Add(pharmacyPage);
            contentPanel.Controls.Add(roomsPage);
            contentPanel.Controls.Add(staffPage);
            contentPanel.Controls.Add(reportsPage);
            contentPanel.Controls.Add(usersPage);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Padding = new Padding(28, 8, 28, 24);
            contentPanel.Size = new Size(1000, 700);
            contentPanel.Name = "contentPanel";
            contentPanel.TabIndex = 0;
            // 
            // overviewPage
            // 
            overviewPage.Dock = DockStyle.Fill;
            overviewPage.Size = new Size(900, 600);
            overviewPage.Visible = false;
            overviewPage.Name = "overviewPage";
            overviewPage.TabIndex = 0;
            // 
            // patientsPage
            // 
            patientsPage.Dock = DockStyle.Fill;
            patientsPage.Size = new Size(900, 600);
            patientsPage.Visible = false;
            patientsPage.Name = "patientsPage";
            patientsPage.TabIndex = 1;
            // 
            // doctorsPage
            // 
            doctorsPage.Dock = DockStyle.Fill;
            doctorsPage.Size = new Size(900, 600);
            doctorsPage.Visible = false;
            doctorsPage.Name = "doctorsPage";
            doctorsPage.TabIndex = 2;
            // 
            // appointmentsPage
            // 
            appointmentsPage.Dock = DockStyle.Fill;
            appointmentsPage.Size = new Size(900, 600);
            appointmentsPage.Visible = false;
            appointmentsPage.Name = "appointmentsPage";
            appointmentsPage.TabIndex = 3;
            // 
            // medicalRecordsPage
            // 
            medicalRecordsPage.Dock = DockStyle.Fill;
            medicalRecordsPage.Size = new Size(900, 600);
            medicalRecordsPage.Visible = false;
            medicalRecordsPage.Name = "medicalRecordsPage";
            medicalRecordsPage.TabIndex = 4;
            // 
            // billingPage
            // 
            billingPage.Dock = DockStyle.Fill;
            billingPage.Size = new Size(900, 600);
            billingPage.Visible = false;
            billingPage.Name = "billingPage";
            billingPage.TabIndex = 5;
            // 
            // pharmacyPage
            // 
            pharmacyPage.Dock = DockStyle.Fill;
            pharmacyPage.Size = new Size(900, 600);
            pharmacyPage.Visible = false;
            pharmacyPage.Name = "pharmacyPage";
            pharmacyPage.TabIndex = 6;
            // 
            // roomsPage
            // 
            roomsPage.Dock = DockStyle.Fill;
            roomsPage.Size = new Size(900, 600);
            roomsPage.Visible = false;
            roomsPage.Name = "roomsPage";
            roomsPage.TabIndex = 7;
            // 
            // staffPage
            // 
            staffPage.Dock = DockStyle.Fill;
            staffPage.Size = new Size(900, 600);
            staffPage.Visible = false;
            staffPage.Name = "staffPage";
            staffPage.TabIndex = 8;
            // 
            // reportsPage
            // 
            reportsPage.Dock = DockStyle.Fill;
            reportsPage.Size = new Size(900, 600);
            reportsPage.Visible = false;
            reportsPage.Name = "reportsPage";
            reportsPage.TabIndex = 9;
            // 
            // usersPage
            // 
            usersPage.Dock = DockStyle.Fill;
            usersPage.Size = new Size(900, 600);
            usersPage.Visible = false;
            usersPage.Name = "usersPage";
            usersPage.TabIndex = 10;
            // 
            // headerPanel
            // 
            headerPanel.Controls.Add(pageTitleLabel);
            headerPanel.Controls.Add(welcomeLabel);
            headerPanel.BackColor = Color.White;
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Size = new Size(1000, 72);
            headerPanel.Name = "headerPanel";
            headerPanel.TabIndex = 1;
            // 
            // pageTitleLabel
            // 
            pageTitleLabel.AutoSize = true;
            pageTitleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            pageTitleLabel.ForeColor = Color.FromArgb(25, 38, 63);
            pageTitleLabel.Location = new Point(28, 18);
            pageTitleLabel.Text = "Dashboard";
            pageTitleLabel.Name = "pageTitleLabel";
            pageTitleLabel.TabIndex = 0;
            // 
            // welcomeLabel
            // 
            welcomeLabel.AutoSize = true;
            welcomeLabel.Font = new Font("Segoe UI", 10F);
            welcomeLabel.ForeColor = Color.FromArgb(111, 121, 139);
            welcomeLabel.Location = new Point(780, 26);
            welcomeLabel.Text = "Welcome, admin  ·  Admin";
            welcomeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            welcomeLabel.Name = "welcomeLabel";
            welcomeLabel.TabIndex = 1;
            // 
            // sidebarPanel
            // 
            sidebarPanel.Controls.Add(navFlowPanel);
            sidebarPanel.Controls.Add(userLabel);
            sidebarPanel.Controls.Add(logoutButton);
            sidebarPanel.Controls.Add(brandLabel);
            sidebarPanel.BackColor = Color.FromArgb(22, 32, 54);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Size = new Size(240, 800);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.TabIndex = 1;
            // 
            // navFlowPanel
            // 
            navFlowPanel.Controls.Add(overviewSectionLabel);
            navFlowPanel.Controls.Add(dashboardButton);
            navFlowPanel.Controls.Add(clinicalSectionLabel);
            navFlowPanel.Controls.Add(patientsButton);
            navFlowPanel.Controls.Add(doctorsButton);
            navFlowPanel.Controls.Add(appointmentsButton);
            navFlowPanel.Controls.Add(recordsButton);
            navFlowPanel.Controls.Add(operationsSectionLabel);
            navFlowPanel.Controls.Add(billingButton);
            navFlowPanel.Controls.Add(pharmacyButton);
            navFlowPanel.Controls.Add(roomsButton);
            navFlowPanel.Controls.Add(staffButton);
            navFlowPanel.Controls.Add(administrationSectionLabel);
            navFlowPanel.Controls.Add(reportsButton);
            navFlowPanel.Controls.Add(usersButton);
            navFlowPanel.Dock = DockStyle.Fill;
            navFlowPanel.FlowDirection = FlowDirection.TopDown;
            navFlowPanel.Size = new Size(240, 500);
            navFlowPanel.WrapContents = false;
            navFlowPanel.Name = "navFlowPanel";
            navFlowPanel.TabIndex = 0;
            // 
            // overviewSectionLabel
            // 
            overviewSectionLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            overviewSectionLabel.ForeColor = Color.FromArgb(130, 145, 175);
            overviewSectionLabel.Size = new Size(240, 28);
            overviewSectionLabel.Text = "OVERVIEW";
            overviewSectionLabel.Margin = new Padding(0, 0, 0, 0);
            overviewSectionLabel.Padding = new Padding(24, 0, 0, 4);
            overviewSectionLabel.TextAlign = ContentAlignment.BottomLeft;
            overviewSectionLabel.Name = "overviewSectionLabel";
            overviewSectionLabel.TabIndex = 0;
            // 
            // dashboardButton
            // 
            dashboardButton.BackColor = Color.FromArgb(22, 32, 54);
            dashboardButton.Cursor = Cursors.Hand;
            dashboardButton.FlatAppearance.BorderSize = 0;
            dashboardButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 51, 80);
            dashboardButton.FlatStyle = FlatStyle.Flat;
            dashboardButton.Font = new Font("Segoe UI", 11F);
            dashboardButton.ForeColor = Color.White;
            dashboardButton.Margin = new Padding(0, 0, 0, 0);
            dashboardButton.Padding = new Padding(20, 0, 0, 0);
            dashboardButton.Size = new Size(240, 40);
            dashboardButton.TabStop = false;
            dashboardButton.Text = "▦   Dashboard";
            dashboardButton.TextAlign = ContentAlignment.MiddleLeft;
            dashboardButton.UseMnemonic = false;
            dashboardButton.UseVisualStyleBackColor = false;
            dashboardButton.Name = "dashboardButton";
            dashboardButton.TabIndex = 1;
            dashboardButton.Click += dashboardButton_Click;
            // 
            // clinicalSectionLabel
            // 
            clinicalSectionLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            clinicalSectionLabel.ForeColor = Color.FromArgb(130, 145, 175);
            clinicalSectionLabel.Size = new Size(240, 28);
            clinicalSectionLabel.Text = "CLINICAL";
            clinicalSectionLabel.Margin = new Padding(0, 0, 0, 0);
            clinicalSectionLabel.Padding = new Padding(24, 0, 0, 4);
            clinicalSectionLabel.TextAlign = ContentAlignment.BottomLeft;
            clinicalSectionLabel.Name = "clinicalSectionLabel";
            clinicalSectionLabel.TabIndex = 2;
            // 
            // patientsButton
            // 
            patientsButton.BackColor = Color.FromArgb(22, 32, 54);
            patientsButton.Cursor = Cursors.Hand;
            patientsButton.FlatAppearance.BorderSize = 0;
            patientsButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 51, 80);
            patientsButton.FlatStyle = FlatStyle.Flat;
            patientsButton.Font = new Font("Segoe UI", 11F);
            patientsButton.ForeColor = Color.White;
            patientsButton.Margin = new Padding(0, 0, 0, 0);
            patientsButton.Padding = new Padding(20, 0, 0, 0);
            patientsButton.Size = new Size(240, 40);
            patientsButton.TabStop = false;
            patientsButton.Text = "☺   Patients";
            patientsButton.TextAlign = ContentAlignment.MiddleLeft;
            patientsButton.UseMnemonic = false;
            patientsButton.UseVisualStyleBackColor = false;
            patientsButton.Name = "patientsButton";
            patientsButton.TabIndex = 3;
            patientsButton.Click += patientsButton_Click;
            // 
            // doctorsButton
            // 
            doctorsButton.BackColor = Color.FromArgb(22, 32, 54);
            doctorsButton.Cursor = Cursors.Hand;
            doctorsButton.FlatAppearance.BorderSize = 0;
            doctorsButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 51, 80);
            doctorsButton.FlatStyle = FlatStyle.Flat;
            doctorsButton.Font = new Font("Segoe UI", 11F);
            doctorsButton.ForeColor = Color.White;
            doctorsButton.Margin = new Padding(0, 0, 0, 0);
            doctorsButton.Padding = new Padding(20, 0, 0, 0);
            doctorsButton.Size = new Size(240, 40);
            doctorsButton.TabStop = false;
            doctorsButton.Text = "✚   Doctors";
            doctorsButton.TextAlign = ContentAlignment.MiddleLeft;
            doctorsButton.UseMnemonic = false;
            doctorsButton.UseVisualStyleBackColor = false;
            doctorsButton.Name = "doctorsButton";
            doctorsButton.TabIndex = 4;
            doctorsButton.Click += doctorsButton_Click;
            // 
            // appointmentsButton
            // 
            appointmentsButton.BackColor = Color.FromArgb(22, 32, 54);
            appointmentsButton.Cursor = Cursors.Hand;
            appointmentsButton.FlatAppearance.BorderSize = 0;
            appointmentsButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 51, 80);
            appointmentsButton.FlatStyle = FlatStyle.Flat;
            appointmentsButton.Font = new Font("Segoe UI", 11F);
            appointmentsButton.ForeColor = Color.White;
            appointmentsButton.Margin = new Padding(0, 0, 0, 0);
            appointmentsButton.Padding = new Padding(20, 0, 0, 0);
            appointmentsButton.Size = new Size(240, 40);
            appointmentsButton.TabStop = false;
            appointmentsButton.Text = "🗓   Appointments";
            appointmentsButton.TextAlign = ContentAlignment.MiddleLeft;
            appointmentsButton.UseMnemonic = false;
            appointmentsButton.UseVisualStyleBackColor = false;
            appointmentsButton.Name = "appointmentsButton";
            appointmentsButton.TabIndex = 5;
            appointmentsButton.Click += appointmentsButton_Click;
            // 
            // recordsButton
            // 
            recordsButton.BackColor = Color.FromArgb(22, 32, 54);
            recordsButton.Cursor = Cursors.Hand;
            recordsButton.FlatAppearance.BorderSize = 0;
            recordsButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 51, 80);
            recordsButton.FlatStyle = FlatStyle.Flat;
            recordsButton.Font = new Font("Segoe UI", 11F);
            recordsButton.ForeColor = Color.White;
            recordsButton.Margin = new Padding(0, 0, 0, 0);
            recordsButton.Padding = new Padding(20, 0, 0, 0);
            recordsButton.Size = new Size(240, 40);
            recordsButton.TabStop = false;
            recordsButton.Text = "☰   Medical Records";
            recordsButton.TextAlign = ContentAlignment.MiddleLeft;
            recordsButton.UseMnemonic = false;
            recordsButton.UseVisualStyleBackColor = false;
            recordsButton.Name = "recordsButton";
            recordsButton.TabIndex = 6;
            recordsButton.Click += recordsButton_Click;
            // 
            // operationsSectionLabel
            // 
            operationsSectionLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            operationsSectionLabel.ForeColor = Color.FromArgb(130, 145, 175);
            operationsSectionLabel.Size = new Size(240, 28);
            operationsSectionLabel.Text = "OPERATIONS";
            operationsSectionLabel.Margin = new Padding(0, 0, 0, 0);
            operationsSectionLabel.Padding = new Padding(24, 0, 0, 4);
            operationsSectionLabel.TextAlign = ContentAlignment.BottomLeft;
            operationsSectionLabel.Name = "operationsSectionLabel";
            operationsSectionLabel.TabIndex = 7;
            // 
            // billingButton
            // 
            billingButton.BackColor = Color.FromArgb(22, 32, 54);
            billingButton.Cursor = Cursors.Hand;
            billingButton.FlatAppearance.BorderSize = 0;
            billingButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 51, 80);
            billingButton.FlatStyle = FlatStyle.Flat;
            billingButton.Font = new Font("Segoe UI", 11F);
            billingButton.ForeColor = Color.White;
            billingButton.Margin = new Padding(0, 0, 0, 0);
            billingButton.Padding = new Padding(20, 0, 0, 0);
            billingButton.Size = new Size(240, 40);
            billingButton.TabStop = false;
            billingButton.Text = "$   Billing";
            billingButton.TextAlign = ContentAlignment.MiddleLeft;
            billingButton.UseMnemonic = false;
            billingButton.UseVisualStyleBackColor = false;
            billingButton.Name = "billingButton";
            billingButton.TabIndex = 8;
            billingButton.Click += billingButton_Click;
            // 
            // pharmacyButton
            // 
            pharmacyButton.BackColor = Color.FromArgb(22, 32, 54);
            pharmacyButton.Cursor = Cursors.Hand;
            pharmacyButton.FlatAppearance.BorderSize = 0;
            pharmacyButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 51, 80);
            pharmacyButton.FlatStyle = FlatStyle.Flat;
            pharmacyButton.Font = new Font("Segoe UI", 11F);
            pharmacyButton.ForeColor = Color.White;
            pharmacyButton.Margin = new Padding(0, 0, 0, 0);
            pharmacyButton.Padding = new Padding(20, 0, 0, 0);
            pharmacyButton.Size = new Size(240, 40);
            pharmacyButton.TabStop = false;
            pharmacyButton.Text = "℞   Pharmacy";
            pharmacyButton.TextAlign = ContentAlignment.MiddleLeft;
            pharmacyButton.UseMnemonic = false;
            pharmacyButton.UseVisualStyleBackColor = false;
            pharmacyButton.Name = "pharmacyButton";
            pharmacyButton.TabIndex = 9;
            pharmacyButton.Click += pharmacyButton_Click;
            // 
            // roomsButton
            // 
            roomsButton.BackColor = Color.FromArgb(22, 32, 54);
            roomsButton.Cursor = Cursors.Hand;
            roomsButton.FlatAppearance.BorderSize = 0;
            roomsButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 51, 80);
            roomsButton.FlatStyle = FlatStyle.Flat;
            roomsButton.Font = new Font("Segoe UI", 11F);
            roomsButton.ForeColor = Color.White;
            roomsButton.Margin = new Padding(0, 0, 0, 0);
            roomsButton.Padding = new Padding(20, 0, 0, 0);
            roomsButton.Size = new Size(240, 40);
            roomsButton.TabStop = false;
            roomsButton.Text = "⌂   Rooms & Beds";
            roomsButton.TextAlign = ContentAlignment.MiddleLeft;
            roomsButton.UseMnemonic = false;
            roomsButton.UseVisualStyleBackColor = false;
            roomsButton.Name = "roomsButton";
            roomsButton.TabIndex = 10;
            roomsButton.Click += roomsButton_Click;
            // 
            // staffButton
            // 
            staffButton.BackColor = Color.FromArgb(22, 32, 54);
            staffButton.Cursor = Cursors.Hand;
            staffButton.FlatAppearance.BorderSize = 0;
            staffButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 51, 80);
            staffButton.FlatStyle = FlatStyle.Flat;
            staffButton.Font = new Font("Segoe UI", 11F);
            staffButton.ForeColor = Color.White;
            staffButton.Margin = new Padding(0, 0, 0, 0);
            staffButton.Padding = new Padding(20, 0, 0, 0);
            staffButton.Size = new Size(240, 40);
            staffButton.TabStop = false;
            staffButton.Text = "☷   Staff";
            staffButton.TextAlign = ContentAlignment.MiddleLeft;
            staffButton.UseMnemonic = false;
            staffButton.UseVisualStyleBackColor = false;
            staffButton.Name = "staffButton";
            staffButton.TabIndex = 11;
            staffButton.Click += staffButton_Click;
            // 
            // administrationSectionLabel
            // 
            administrationSectionLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            administrationSectionLabel.ForeColor = Color.FromArgb(130, 145, 175);
            administrationSectionLabel.Size = new Size(240, 28);
            administrationSectionLabel.Text = "ADMINISTRATION";
            administrationSectionLabel.Margin = new Padding(0, 0, 0, 0);
            administrationSectionLabel.Padding = new Padding(24, 0, 0, 4);
            administrationSectionLabel.TextAlign = ContentAlignment.BottomLeft;
            administrationSectionLabel.Name = "administrationSectionLabel";
            administrationSectionLabel.TabIndex = 12;
            // 
            // reportsButton
            // 
            reportsButton.BackColor = Color.FromArgb(22, 32, 54);
            reportsButton.Cursor = Cursors.Hand;
            reportsButton.FlatAppearance.BorderSize = 0;
            reportsButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 51, 80);
            reportsButton.FlatStyle = FlatStyle.Flat;
            reportsButton.Font = new Font("Segoe UI", 11F);
            reportsButton.ForeColor = Color.White;
            reportsButton.Margin = new Padding(0, 0, 0, 0);
            reportsButton.Padding = new Padding(20, 0, 0, 0);
            reportsButton.Size = new Size(240, 40);
            reportsButton.TabStop = false;
            reportsButton.Text = "▤   Reports";
            reportsButton.TextAlign = ContentAlignment.MiddleLeft;
            reportsButton.UseMnemonic = false;
            reportsButton.UseVisualStyleBackColor = false;
            reportsButton.Name = "reportsButton";
            reportsButton.TabIndex = 13;
            reportsButton.Click += reportsButton_Click;
            // 
            // usersButton
            // 
            usersButton.BackColor = Color.FromArgb(22, 32, 54);
            usersButton.Cursor = Cursors.Hand;
            usersButton.FlatAppearance.BorderSize = 0;
            usersButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 51, 80);
            usersButton.FlatStyle = FlatStyle.Flat;
            usersButton.Font = new Font("Segoe UI", 11F);
            usersButton.ForeColor = Color.White;
            usersButton.Margin = new Padding(0, 0, 0, 0);
            usersButton.Padding = new Padding(20, 0, 0, 0);
            usersButton.Size = new Size(240, 40);
            usersButton.TabStop = false;
            usersButton.Text = "⚙   Users";
            usersButton.TextAlign = ContentAlignment.MiddleLeft;
            usersButton.UseMnemonic = false;
            usersButton.UseVisualStyleBackColor = false;
            usersButton.Name = "usersButton";
            usersButton.TabIndex = 14;
            usersButton.Click += usersButton_Click;
            // 
            // userLabel
            // 
            userLabel.Dock = DockStyle.Bottom;
            userLabel.Font = new Font("Segoe UI", 9F);
            userLabel.ForeColor = Color.FromArgb(170, 182, 205);
            userLabel.Size = new Size(240, 56);
            userLabel.Text = "Signed in as\nadmin (Admin)";
            userLabel.Padding = new Padding(24, 6, 0, 0);
            userLabel.Name = "userLabel";
            userLabel.TabIndex = 1;
            // 
            // logoutButton
            // 
            logoutButton.BackColor = Color.FromArgb(22, 32, 54);
            logoutButton.Cursor = Cursors.Hand;
            logoutButton.Dock = DockStyle.Bottom;
            logoutButton.FlatAppearance.BorderSize = 0;
            logoutButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 51, 80);
            logoutButton.FlatStyle = FlatStyle.Flat;
            logoutButton.Font = new Font("Segoe UI", 11F);
            logoutButton.ForeColor = Color.White;
            logoutButton.Padding = new Padding(20, 0, 0, 0);
            logoutButton.Size = new Size(240, 44);
            logoutButton.TabStop = false;
            logoutButton.Text = "⏻   Log out";
            logoutButton.TextAlign = ContentAlignment.MiddleLeft;
            logoutButton.UseMnemonic = false;
            logoutButton.UseVisualStyleBackColor = false;
            logoutButton.Name = "logoutButton";
            logoutButton.TabIndex = 2;
            logoutButton.Click += logoutButton_Click;
            // 
            // brandLabel
            // 
            brandLabel.Dock = DockStyle.Top;
            brandLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            brandLabel.ForeColor = Color.FromArgb(255, 255, 255);
            brandLabel.Size = new Size(240, 72);
            brandLabel.Text = "✚  HMS";
            brandLabel.Padding = new Padding(22, 0, 0, 0);
            brandLabel.TextAlign = ContentAlignment.MiddleLeft;
            brandLabel.Name = "brandLabel";
            brandLabel.TabIndex = 3;
            // 
            // DashboardForm
            // 
            Controls.Add(mainPanel);
            Controls.Add(sidebarPanel);
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            ClientSize = new Size(1280, 800);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1050, 740);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hospital Management System — Dashboard";
            Name = "DashboardForm";
            navFlowPanel.ResumeLayout(false);
            navFlowPanel.PerformLayout();
            sidebarPanel.ResumeLayout(false);
            sidebarPanel.PerformLayout();
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            contentPanel.ResumeLayout(false);
            contentPanel.PerformLayout();
            mainPanel.ResumeLayout(false);
            mainPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel mainPanel;
        private Panel contentPanel;
        private OverviewPage overviewPage;
        private PatientsPage patientsPage;
        private DoctorsPage doctorsPage;
        private AppointmentsPage appointmentsPage;
        private MedicalRecordsPage medicalRecordsPage;
        private BillingPage billingPage;
        private PharmacyPage pharmacyPage;
        private RoomsPage roomsPage;
        private StaffPage staffPage;
        private ReportsPage reportsPage;
        private UsersPage usersPage;
        private Panel headerPanel;
        private Label pageTitleLabel;
        private Label welcomeLabel;
        private Panel sidebarPanel;
        private FlowLayoutPanel navFlowPanel;
        private Label overviewSectionLabel;
        private Button dashboardButton;
        private Label clinicalSectionLabel;
        private Button patientsButton;
        private Button doctorsButton;
        private Button appointmentsButton;
        private Button recordsButton;
        private Label operationsSectionLabel;
        private Button billingButton;
        private Button pharmacyButton;
        private Button roomsButton;
        private Button staffButton;
        private Label administrationSectionLabel;
        private Button reportsButton;
        private Button usersButton;
        private Label userLabel;
        private Button logoutButton;
        private Label brandLabel;
    }
}
