using System.Data;
using System.Globalization;

namespace hospital_mangement_project;

/// <summary>Add / edit dialog for a appointment.</summary>
public partial class AppointmentEditForm : Form, IEditDialog
{
    private bool isNew = true;

    public Dictionary<string, object?> Values { get; } = new();

    public AppointmentEditForm()
    {
        InitializeComponent();
    }

    /// <summary>Fills the controls from an existing row, or leaves them blank for a new record.</summary>
    public void LoadRecord(DataRow? row)
    {
        isNew = row is null;
        Text = isNew ? "Add appointment" : "Edit appointment";
        DialogSupport.FillLookup(patientComboBox, "SELECT Id, printf('P%04d', Id) || ' — ' || Name FROM Patients ORDER BY Name", false, DialogSupport.Text(row, "PatientId"));
        DialogSupport.FillLookup(doctorComboBox, "SELECT Name, Name || ' — ' || Specialty FROM Doctors ORDER BY Name", false, DialogSupport.Text(row, "Doctor"));
        DialogSupport.SetDate(datePicker, DialogSupport.Text(row, "AppointmentDate"));
        DialogSupport.SetDate(timePicker, DialogSupport.Text(row, "AppointmentTime"));
        DialogSupport.SelectChoice(statusComboBox, DialogSupport.Text(row, "Status"));
    }

    private void saveButton_Click(object? sender, EventArgs e)
    {
        if (patientComboBox.SelectedItem is not LookupItem { Value: not null })
        {
            DialogSupport.Warn(this, "Patient is required.");
            patientComboBox.Focus();
            return;
        }
        if (doctorComboBox.SelectedItem is not LookupItem { Value: not null })
        {
            DialogSupport.Warn(this, "Doctor is required.");
            doctorComboBox.Focus();
            return;
        }
        if (statusComboBox.SelectedItem is null)
        {
            DialogSupport.Warn(this, "Status is required.");
            statusComboBox.Focus();
            return;
        }

        Values.Clear();
        Values["PatientId"] = (patientComboBox.SelectedItem as LookupItem)?.Value;
        Values["Doctor"] = (doctorComboBox.SelectedItem as LookupItem)?.Value;
        Values["AppointmentDate"] = datePicker.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        Values["AppointmentTime"] = timePicker.Value.ToString("HH:mm", CultureInfo.InvariantCulture);
        Values["Status"] = statusComboBox.SelectedItem as string ?? "";

        DialogResult = DialogResult.OK;
        Close();
    }
}
