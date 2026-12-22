using System.Data;
using System.Globalization;

namespace hospital_mangement_project;

/// <summary>Add / edit dialog for a appointment.</summary>
public partial class BookingForm : Form, IEditDialog
{
    private bool isNew = true;

    public Dictionary<string, object?> Values { get; } = new();

    public BookingForm()
    {
        InitializeComponent();
    }

    /// <summary>Fills the controls from an existing row, or leaves them blank for a new record.</summary>
    public void LoadRecord(DataRow? row)
    {
        isNew = row is null;
        Text = isNew ? "Book appointment" : "Book appointment";
        DialogSupport.FillLookup(doctorComboBox, "SELECT Name, Name || ' — ' || Specialty FROM Doctors WHERE Status = 'Available' ORDER BY Name", false, DialogSupport.Text(row, "Doctor"));
        DialogSupport.SetDate(datePicker, DialogSupport.Text(row, "AppointmentDate"));
        DialogSupport.SetDate(timePicker, DialogSupport.Text(row, "AppointmentTime"));
    }

    private void saveButton_Click(object? sender, EventArgs e)
    {
        if (doctorComboBox.SelectedItem is not LookupItem { Value: not null })
        {
            DialogSupport.Warn(this, "Doctor is required.");
            doctorComboBox.Focus();
            return;
        }

        Values.Clear();
        Values["Doctor"] = (doctorComboBox.SelectedItem as LookupItem)?.Value;
        Values["AppointmentDate"] = datePicker.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        Values["AppointmentTime"] = timePicker.Value.ToString("HH:mm", CultureInfo.InvariantCulture);
        if (datePicker.Value.Date < DateTime.Today)
        {
            DialogSupport.Warn(this, "Choose today or a future date.");
            datePicker.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
