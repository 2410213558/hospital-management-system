namespace hospital_mangement_project
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            try
            {
                HospitalDatabase.Initialize();
            }
            catch (Exception exception)
            {
                loginButton.Enabled = false;
                statusLabel.Text = "Database unavailable";
                MessageBox.Show(this, $"The hospital database could not be opened.\n\n{exception.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PasswordBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;
            e.SuppressKeyPress = true;
            LoginButton_Click(this, EventArgs.Empty);
        }

        private void LoginButton_Click(object? sender, EventArgs e)
        {
            var username = usernameBox.Text.Trim();
            var password = passwordBox.Text;
            if (username.Length == 0 || password.Length == 0)
            {
                statusLabel.Text = "Enter your username and password.";
                return;
            }

            try
            {
                statusLabel.Text = "Checking credentials...";
                if (!HospitalDatabase.Authenticate(username, password))
                {
                    statusLabel.Text = "Username or password is incorrect.";
                    passwordBox.Clear();
                    passwordBox.Focus();
                    return;
                }

                var role = HospitalDatabase.GetRole(username);
                Form? workspace;
                if (role == "Patient")
                {
                    var patientId = HospitalDatabase.GetPatientId(username);
                    if (patientId is null)
                    {
                        statusLabel.Text = "This patient login is not linked to a patient record.";
                        passwordBox.Clear();
                        return;
                    }
                    workspace = new PatientPortalForm(username, patientId.Value);
                }
                else
                    workspace = new DashboardForm(username, role);

                Hide();
                using (workspace)
                    workspace.ShowDialog(this);
                passwordBox.Clear();
                statusLabel.Text = "Signed out. Enter your credentials to continue.";
                Show();
                Activate();
            }
            catch (Exception exception)
            {
                statusLabel.Text = "Login failed.";
                Show();
                Activate();
                MessageBox.Show(this, $"Login could not be completed.\n\n{exception.Message}", "Login error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void loginCard_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
