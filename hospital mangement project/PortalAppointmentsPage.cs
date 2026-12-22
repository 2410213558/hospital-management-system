namespace hospital_mangement_project;

/// <summary>The patient's appointments: request a new one or cancel an existing one.</summary>
public partial class PortalAppointmentsPage : UserControl, IReloadable
{
    /// <summary>The logged-in patient. Every query on this page is limited to this id.</summary>
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public long PatientId { get; set; }

    public PortalAppointmentsPage()
    {
        InitializeComponent();
    }

    public void Reload()
    {
        try
        {
            dataGrid.DataSource = HospitalDatabase.Query("""
                SELECT Id, printf('A%03d', Id) AS [Appointment ID], Doctor, strftime('%d/%m/%Y', AppointmentDate) AS Date,
                       AppointmentTime AS Time, Status
                FROM Appointments WHERE PatientId = $p ORDER BY AppointmentDate DESC, AppointmentTime DESC
                """, ("$p", PatientId));
            countLabel.Text = $"{dataGrid.Rows.Count} shown";
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"Your data could not be loaded.\n\n{exception.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void searchTextBox_TextChanged(object? sender, EventArgs e)
    {
        UiStyle.ApplyFilter(dataGrid, searchTextBox.Text);
        countLabel.Text = $"{dataGrid.Rows.Count} shown";
    }

    private void dataGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) => UiStyle.ColorStatus(sender, e);

    private void dataGrid_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        if (dataGrid.Columns.Contains("Id"))
            dataGrid.Columns["Id"]!.Visible = false;
    }

    private void bookButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new BookingForm();
        dialog.LoadRecord(null);
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
            return;
        try
        {
            HospitalDatabase.BookAppointment(PatientId, Convert.ToString(dialog.Values["Doctor"])!, Convert.ToString(dialog.Values["AppointmentDate"])!, Convert.ToString(dialog.Values["AppointmentTime"])!);
            Reload();
            MessageBox.Show(this, "Your appointment request was sent. It will show as Pending until the hospital confirms it.", "Appointment requested", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"The appointment could not be booked.\n\n{exception.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void cancelButton_Click(object? sender, EventArgs e)
    {
        if (dataGrid.CurrentRow is not { } row || !dataGrid.Columns.Contains("Id"))
        {
            MessageBox.Show(this, "Select an appointment first.", "Appointments", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (MessageBox.Show(this, "Cancel the selected appointment?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;
        try
        {
            if (!HospitalDatabase.CancelAppointment(PatientId, Convert.ToInt64(row.Cells["Id"].Value)))
                MessageBox.Show(this, "Only pending, scheduled or confirmed appointments can be cancelled.", "Appointments", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Reload();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"The appointment could not be cancelled.\n\n{exception.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
