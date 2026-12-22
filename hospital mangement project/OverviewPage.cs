namespace hospital_mangement_project;

/// <summary>Dashboard overview: key numbers, recent activity and alerts.</summary>
public partial class OverviewPage : UserControl, IReloadable
{
    public OverviewPage()
    {
        InitializeComponent();
    }

    public void Reload()
    {
        try
        {
            patientsCountLabel.Text = HospitalDatabase.Scalar("SELECT COUNT(*) FROM Patients").ToString("0");
            doctorsCountLabel.Text = HospitalDatabase.Scalar("SELECT COUNT(*) FROM Doctors").ToString("0");
            staffCountLabel.Text = HospitalDatabase.Scalar("SELECT COUNT(*) FROM Staff").ToString("0");
            appointmentsCountLabel.Text = HospitalDatabase.Scalar("SELECT COUNT(*) FROM Appointments").ToString("0");
            unpaidCountLabel.Text = HospitalDatabase.Scalar("SELECT COUNT(*) FROM Invoices WHERE Status <> 'Paid'").ToString("0");
            revenueCountLabel.Text = HospitalDatabase.Scalar("SELECT SUM(Amount) FROM Invoices WHERE Status = 'Paid'").ToString("N0");

            recentAppointmentsGrid.DataSource = HospitalDatabase.Query("""
                SELECT p.Name AS Patient, a.Doctor, strftime('%d/%m/%Y', a.AppointmentDate) AS Date, a.AppointmentTime AS Time, a.Status
                FROM Appointments a JOIN Patients p ON p.Id = a.PatientId
                ORDER BY a.AppointmentDate DESC, a.AppointmentTime DESC LIMIT 8
                """);
            recentPatientsGrid.DataSource = HospitalDatabase.Query("SELECT printf('P%04d', Id) AS ID, Name, Phone FROM Patients ORDER BY Id DESC LIMIT 8");

            alertsListBox.Items.Clear();
            foreach (System.Data.DataRow row in HospitalDatabase.Query("SELECT Name, Stock, ExpiryDate < date('now') AS Expired FROM Medicines WHERE Stock < 10 OR ExpiryDate < date('now')").Rows)
                alertsListBox.Items.Add(Convert.ToInt64(row["Expired"]) == 1 ? $"⚠ {row["Name"]} has expired" : $"⚠ {row["Name"]}: only {row["Stock"]} left");
            foreach (System.Data.DataRow row in HospitalDatabase.Query("SELECT RoomNumber FROM Rooms WHERE Occupied >= Beds").Rows)
                alertsListBox.Items.Add($"⚠ Room {row["RoomNumber"]} is full");
            var unpaid = (int)HospitalDatabase.Scalar("SELECT COUNT(*) FROM Invoices WHERE Status = 'Unpaid'");
            if (unpaid > 0)
                alertsListBox.Items.Add($"⚠ {unpaid} unpaid invoice(s)");
            if (alertsListBox.Items.Count == 0)
                alertsListBox.Items.Add("No alerts");
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"Dashboard data could not be loaded.\n\n{exception.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void recentAppointmentsGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) => UiStyle.ColorStatus(sender, e);

    private void recentPatientsGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) => UiStyle.ColorStatus(sender, e);
}
