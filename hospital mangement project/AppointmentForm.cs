namespace hospital_mangement_project;

public partial class AppointmentForm : Form
{
    public AppointmentForm()
    {
        InitializeComponent();
        if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            LoadAppointments();
    }

    private void LoadAppointments()
    {
        try
        {
            appointmentsGrid.DataSource = HospitalDatabase.GetAppointments();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"Appointment data could not be loaded.\n\n{exception.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
