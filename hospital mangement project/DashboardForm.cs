namespace hospital_mangement_project;

/// <summary>Main window for staff, doctors and administrators: sidebar navigation plus one page per module.</summary>
public partial class DashboardForm : Form
{
    private static readonly Color SidebarColor = Color.FromArgb(22, 32, 54);
    private static readonly Color ActiveColor = Color.FromArgb(146, 12, 52);

    private readonly string username = "Administrator";
    private readonly string role = "Admin";
    private Button[] navButtons = Array.Empty<Button>();

    /// <summary>Used by the Visual Studio designer.</summary>
    public DashboardForm()
    {
        InitializeComponent();
    }

    public DashboardForm(string username, string role) : this()
    {
        this.username = username;
        this.role = role;
        navButtons = new[] { dashboardButton, patientsButton, doctorsButton, appointmentsButton, recordsButton, billingButton, pharmacyButton, roomsButton, staffButton, reportsButton, usersButton };
        userLabel.Text = $"Signed in as\n{username} ({role})";
        welcomeLabel.Text = $"Welcome, {username}  ·  {role}";
        welcomeLabel.Left = headerPanel.ClientSize.Width - welcomeLabel.Width - 28;
        ApplyRole();
        ShowPage(overviewPage, dashboardButton, "Dashboard");
    }

    /// <summary>Hides the sidebar entries the signed-in role may not open.</summary>
    private void ApplyRole()
    {
        patientsButton.Visible = Entities.CanOpen(Entities.Patients, role);
        doctorsButton.Visible = Entities.CanOpen(Entities.Doctors, role);
        appointmentsButton.Visible = Entities.CanOpen(Entities.Appointments, role);
        recordsButton.Visible = Entities.CanOpen(Entities.MedicalRecords, role);
        billingButton.Visible = Entities.CanOpen(Entities.Invoices, role);
        pharmacyButton.Visible = Entities.CanOpen(Entities.Medicines, role);
        roomsButton.Visible = Entities.CanOpen(Entities.Rooms, role);
        staffButton.Visible = Entities.CanOpen(Entities.Staff, role);
        usersButton.Visible = Entities.CanOpen(Entities.Users, role);
        reportsButton.Visible = role == "Admin";
        operationsSectionLabel.Visible = billingButton.Visible;
        administrationSectionLabel.Visible = reportsButton.Visible;
    }

    private void ShowPage(Control page, Button button, string title)
    {
        foreach (var other in navButtons)
            other.BackColor = other == button ? ActiveColor : SidebarColor;
        foreach (Control candidate in contentPanel.Controls)
            candidate.Visible = candidate == page;
        pageTitleLabel.Text = title;
        if (page is IReloadable reloadable)
            reloadable.Reload();
    }

    private void dashboardButton_Click(object? sender, EventArgs e) => ShowPage(overviewPage, dashboardButton, "Dashboard");

    private void patientsButton_Click(object? sender, EventArgs e) => ShowPage(patientsPage, patientsButton, "Patients");

    private void doctorsButton_Click(object? sender, EventArgs e) => ShowPage(doctorsPage, doctorsButton, "Doctors");

    private void appointmentsButton_Click(object? sender, EventArgs e) => ShowPage(appointmentsPage, appointmentsButton, "Appointments");

    private void recordsButton_Click(object? sender, EventArgs e) => ShowPage(medicalRecordsPage, recordsButton, "Medical Records");

    private void billingButton_Click(object? sender, EventArgs e) => ShowPage(billingPage, billingButton, "Billing");

    private void pharmacyButton_Click(object? sender, EventArgs e) => ShowPage(pharmacyPage, pharmacyButton, "Pharmacy");

    private void roomsButton_Click(object? sender, EventArgs e) => ShowPage(roomsPage, roomsButton, "Rooms & Beds");

    private void staffButton_Click(object? sender, EventArgs e) => ShowPage(staffPage, staffButton, "Staff");

    private void reportsButton_Click(object? sender, EventArgs e) => ShowPage(reportsPage, reportsButton, "Reports");

    private void usersButton_Click(object? sender, EventArgs e) => ShowPage(usersPage, usersButton, "Users");

    private void logoutButton_Click(object? sender, EventArgs e) => Close();
}
