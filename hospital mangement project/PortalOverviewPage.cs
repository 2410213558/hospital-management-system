namespace hospital_mangement_project;

/// <summary>Patient home: a greeting, three key numbers and the next appointments.</summary>
public partial class PortalOverviewPage : UserControl, IReloadable
{
    /// <summary>The logged-in patient. Every query on this page is limited to this id.</summary>
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public long PatientId { get; set; }

    public PortalOverviewPage()
    {
        InitializeComponent();
    }

    public void Reload()
    {
        try
        {
            var patient = HospitalDatabase.Query("SELECT Name FROM Patients WHERE Id = $p", ("$p", PatientId));
            greetingLabel.Text = patient.Rows.Count > 0 ? $"Hello, {patient.Rows[0][0]}." : "Hello.";
            var today = DateTime.Today.ToString("yyyy-MM-dd");
            upcomingCountLabel.Text = Convert.ToString(HospitalDatabase.Query("SELECT COUNT(*) FROM Appointments WHERE PatientId = $p AND AppointmentDate >= $d AND Status <> 'Cancelled'", ("$p", PatientId), ("$d", today)).Rows[0][0]);
            recordsCountLabel.Text = Convert.ToString(HospitalDatabase.Query("SELECT COUNT(*) FROM MedicalRecords WHERE PatientId = $p", ("$p", PatientId)).Rows[0][0]);
            billsCountLabel.Text = Convert.ToDouble(HospitalDatabase.Query("SELECT COALESCE(SUM(Amount), 0) FROM Invoices WHERE PatientId = $p AND Status <> 'Paid'", ("$p", PatientId)).Rows[0][0]).ToString("N2");
            nextGrid.DataSource = HospitalDatabase.Query("""
                SELECT Doctor, strftime('%d/%m/%Y', AppointmentDate) AS Date, AppointmentTime AS Time, Status
                FROM Appointments WHERE PatientId = $p AND AppointmentDate >= $d AND Status <> 'Cancelled'
                ORDER BY AppointmentDate, AppointmentTime LIMIT 8
                """, ("$p", PatientId), ("$d", today));
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"Your data could not be loaded.\n\n{exception.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void nextGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) => UiStyle.ColorStatus(sender, e);
}
