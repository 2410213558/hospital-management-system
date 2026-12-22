namespace hospital_mangement_project;

/// <summary>What a patient sees after logging in: only their own appointments, records, bills and profile.</summary>
public partial class PatientPortalForm : Form
{
    private static readonly Color SidebarColor = Color.FromArgb(22, 32, 54);
    private static readonly Color ActiveColor = Color.FromArgb(146, 12, 52);

    private Button[] navButtons = Array.Empty<Button>();

    /// <summary>Used by the Visual Studio designer.</summary>
    public PatientPortalForm()
    {
        InitializeComponent();
    }

    public PatientPortalForm(string username, long patientId) : this()
    {
        navButtons = new[] { overviewButton, appointmentsButton, recordsButton, billsButton, profileButton };
        userLabel.Text = $"Signed in as\n{username}";
        welcomeLabel.Text = $"Welcome, {username}  ·  Patient";
        welcomeLabel.Left = headerPanel.ClientSize.Width - welcomeLabel.Width - 28;
        // Every page only ever queries this patient's own rows.
        overviewPage.PatientId = patientId;
        appointmentsPage.PatientId = patientId;
        recordsPage.PatientId = patientId;
        billsPage.PatientId = patientId;
        profilePage.PatientId = patientId;
        ShowPage(overviewPage, overviewButton, "Overview");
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

    private void overviewButton_Click(object? sender, EventArgs e) => ShowPage(overviewPage, overviewButton, "Overview");

    private void appointmentsButton_Click(object? sender, EventArgs e) => ShowPage(appointmentsPage, appointmentsButton, "Appointments");

    private void recordsButton_Click(object? sender, EventArgs e) => ShowPage(recordsPage, recordsButton, "Medical Records");

    private void billsButton_Click(object? sender, EventArgs e) => ShowPage(billsPage, billsButton, "Bills");

    private void profileButton_Click(object? sender, EventArgs e) => ShowPage(profilePage, profileButton, "Profile");

    private void logoutButton_Click(object? sender, EventArgs e) => Close();
}
