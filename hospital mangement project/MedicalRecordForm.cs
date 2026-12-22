namespace hospital_mangement_project;

public partial class MedicalRecordForm : Form
{
    public MedicalRecordForm()
    {
        InitializeComponent();
        if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            LoadRecords();
    }

    private void LoadRecords()
    {
        try
        {
            recordsGrid.DataSource = HospitalDatabase.GetMedicalRecords();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"Medical records could not be loaded.\n\n{exception.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
