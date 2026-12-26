namespace hospital_mangement_project;

public partial class PatientForm : Form
{
    public PatientForm()
    {
        InitializeComponent();
        if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            LoadPatients();
    }

    private void LoadPatients()
    {
        try
        {
            patientsGrid.DataSource = HospitalDatabase.GetPatients();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"Patient data could not be loaded.\n\n{exception.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SavePatient_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(patientNameBox.Text))
        {
            MessageBox.Show(this, "Enter full name.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            patientNameBox.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(phoneBox.Text))
        {
            MessageBox.Show(this, "Enter phone number.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            phoneBox.Focus();
            return;
        }

        try
        {
            HospitalDatabase.AddPatient(patientNameBox.Text, genderBox.Text, birthDatePicker.Value, phoneBox.Text);
            LoadPatients();
            patientNameBox.Clear();
            phoneBox.Clear();
            MessageBox.Show(this, "Patient saved successfully.", "Patient saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"Patient could not be saved.\n\n{exception.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
