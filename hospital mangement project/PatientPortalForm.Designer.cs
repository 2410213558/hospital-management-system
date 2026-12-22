#nullable disable
namespace hospital_mangement_project
{
    partial class PatientPortalForm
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
            overviewPage = new PortalOverviewPage();
            appointmentsPage = new PortalAppointmentsPage();
            recordsPage = new PortalRecordsPage();
            billsPage = new PortalBillsPage();
            profilePage = new PortalProfilePage();
            headerPanel = new Panel();
            pageTitleLabel = new Label();
            welcomeLabel = new Label();
            sidebarPanel = new Panel();
            navFlowPanel = new FlowLayoutPanel();
            menuSectionLabel = new Label();
            overviewButton = new Button();
            appointmentsButton = new Button();
            recordsButton = new Button();
            billsButton = new Button();
            profileButton = new Button();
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
            contentPanel.Controls.Add(appointmentsPage);
            contentPanel.Controls.Add(recordsPage);
            contentPanel.Controls.Add(billsPage);
            contentPanel.Controls.Add(profilePage);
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
            // appointmentsPage
            // 
            appointmentsPage.Dock = DockStyle.Fill;
            appointmentsPage.Size = new Size(900, 600);
            appointmentsPage.Visible = false;
            appointmentsPage.Name = "appointmentsPage";
            appointmentsPage.TabIndex = 1;
            // 
            // recordsPage
            // 
            recordsPage.Dock = DockStyle.Fill;
            recordsPage.Size = new Size(900, 600);
            recordsPage.Visible = false;
            recordsPage.Name = "recordsPage";
            recordsPage.TabIndex = 2;
            // 
            // billsPage
            // 
            billsPage.Dock = DockStyle.Fill;
            billsPage.Size = new Size(900, 600);
            billsPage.Visible = false;
            billsPage.Name = "billsPage";
            billsPage.TabIndex = 3;
            // 
            // profilePage
            // 
            profilePage.Dock = DockStyle.Fill;
            profilePage.Size = new Size(900, 600);
            profilePage.Visible = false;
            profilePage.Name = "profilePage";
            profilePage.TabIndex = 4;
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
            pageTitleLabel.Text = "Overview";
            pageTitleLabel.Name = "pageTitleLabel";
            pageTitleLabel.TabIndex = 0;
            // 
            // welcomeLabel
            // 
            welcomeLabel.AutoSize = true;
            welcomeLabel.Font = new Font("Segoe UI", 10F);
            welcomeLabel.ForeColor = Color.FromArgb(111, 121, 139);
            welcomeLabel.Location = new Point(780, 26);
            welcomeLabel.Text = "Welcome, patient  ·  Patient";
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
            navFlowPanel.Controls.Add(menuSectionLabel);
            navFlowPanel.Controls.Add(overviewButton);
            navFlowPanel.Controls.Add(appointmentsButton);
            navFlowPanel.Controls.Add(recordsButton);
            navFlowPanel.Controls.Add(billsButton);
            navFlowPanel.Controls.Add(profileButton);
            navFlowPanel.Dock = DockStyle.Fill;
            navFlowPanel.FlowDirection = FlowDirection.TopDown;
            navFlowPanel.Size = new Size(240, 500);
            navFlowPanel.WrapContents = false;
            navFlowPanel.Name = "navFlowPanel";
            navFlowPanel.TabIndex = 0;
            // 
            // menuSectionLabel
            // 
            menuSectionLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            menuSectionLabel.ForeColor = Color.FromArgb(130, 145, 175);
            menuSectionLabel.Size = new Size(240, 28);
            menuSectionLabel.Text = "MY HEALTH";
            menuSectionLabel.Margin = new Padding(0, 0, 0, 0);
            menuSectionLabel.Padding = new Padding(24, 0, 0, 4);
            menuSectionLabel.TextAlign = ContentAlignment.BottomLeft;
            menuSectionLabel.Name = "menuSectionLabel";
            menuSectionLabel.TabIndex = 0;
            // 
            // overviewButton
            // 
            overviewButton.BackColor = Color.FromArgb(22, 32, 54);
            overviewButton.Cursor = Cursors.Hand;
            overviewButton.FlatAppearance.BorderSize = 0;
            overviewButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 51, 80);
            overviewButton.FlatStyle = FlatStyle.Flat;
            overviewButton.Font = new Font("Segoe UI", 11F);
            overviewButton.ForeColor = Color.White;
            overviewButton.Margin = new Padding(0, 0, 0, 0);
            overviewButton.Padding = new Padding(20, 0, 0, 0);
            overviewButton.Size = new Size(240, 40);
            overviewButton.TabStop = false;
            overviewButton.Text = "▦   Overview";
            overviewButton.TextAlign = ContentAlignment.MiddleLeft;
            overviewButton.UseMnemonic = false;
            overviewButton.UseVisualStyleBackColor = false;
            overviewButton.Name = "overviewButton";
            overviewButton.TabIndex = 1;
            overviewButton.Click += overviewButton_Click;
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
            appointmentsButton.TabIndex = 2;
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
            recordsButton.TabIndex = 3;
            recordsButton.Click += recordsButton_Click;
            // 
            // billsButton
            // 
            billsButton.BackColor = Color.FromArgb(22, 32, 54);
            billsButton.Cursor = Cursors.Hand;
            billsButton.FlatAppearance.BorderSize = 0;
            billsButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 51, 80);
            billsButton.FlatStyle = FlatStyle.Flat;
            billsButton.Font = new Font("Segoe UI", 11F);
            billsButton.ForeColor = Color.White;
            billsButton.Margin = new Padding(0, 0, 0, 0);
            billsButton.Padding = new Padding(20, 0, 0, 0);
            billsButton.Size = new Size(240, 40);
            billsButton.TabStop = false;
            billsButton.Text = "$   Bills";
            billsButton.TextAlign = ContentAlignment.MiddleLeft;
            billsButton.UseMnemonic = false;
            billsButton.UseVisualStyleBackColor = false;
            billsButton.Name = "billsButton";
            billsButton.TabIndex = 4;
            billsButton.Click += billsButton_Click;
            // 
            // profileButton
            // 
            profileButton.BackColor = Color.FromArgb(22, 32, 54);
            profileButton.Cursor = Cursors.Hand;
            profileButton.FlatAppearance.BorderSize = 0;
            profileButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 51, 80);
            profileButton.FlatStyle = FlatStyle.Flat;
            profileButton.Font = new Font("Segoe UI", 11F);
            profileButton.ForeColor = Color.White;
            profileButton.Margin = new Padding(0, 0, 0, 0);
            profileButton.Padding = new Padding(20, 0, 0, 0);
            profileButton.Size = new Size(240, 40);
            profileButton.TabStop = false;
            profileButton.Text = "☺   Profile";
            profileButton.TextAlign = ContentAlignment.MiddleLeft;
            profileButton.UseMnemonic = false;
            profileButton.UseVisualStyleBackColor = false;
            profileButton.Name = "profileButton";
            profileButton.TabIndex = 5;
            profileButton.Click += profileButton_Click;
            // 
            // userLabel
            // 
            userLabel.Dock = DockStyle.Bottom;
            userLabel.Font = new Font("Segoe UI", 9F);
            userLabel.ForeColor = Color.FromArgb(170, 182, 205);
            userLabel.Size = new Size(240, 56);
            userLabel.Text = "Signed in as\npatient";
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
            // PatientPortalForm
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
            Text = "Hospital Management System — Patient Portal";
            Name = "PatientPortalForm";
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
        private PortalOverviewPage overviewPage;
        private PortalAppointmentsPage appointmentsPage;
        private PortalRecordsPage recordsPage;
        private PortalBillsPage billsPage;
        private PortalProfilePage profilePage;
        private Panel headerPanel;
        private Label pageTitleLabel;
        private Label welcomeLabel;
        private Panel sidebarPanel;
        private FlowLayoutPanel navFlowPanel;
        private Label menuSectionLabel;
        private Button overviewButton;
        private Button appointmentsButton;
        private Button recordsButton;
        private Button billsButton;
        private Button profileButton;
        private Label userLabel;
        private Button logoutButton;
        private Label brandLabel;
    }
}
