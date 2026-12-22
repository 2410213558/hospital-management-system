using System.Data;
using System.Globalization;

namespace hospital_mangement_project;

/// <summary>Add / edit dialog for a invoice.</summary>
public partial class InvoiceEditForm : Form, IEditDialog
{
    private bool isNew = true;

    public Dictionary<string, object?> Values { get; } = new();

    public InvoiceEditForm()
    {
        InitializeComponent();
    }

    /// <summary>Fills the controls from an existing row, or leaves them blank for a new record.</summary>
    public void LoadRecord(DataRow? row)
    {
        isNew = row is null;
        Text = isNew ? "Add invoice" : "Edit invoice";
        DialogSupport.FillLookup(patientComboBox, "SELECT Id, printf('P%04d', Id) || ' — ' || Name FROM Patients ORDER BY Name", false, DialogSupport.Text(row, "PatientId"));
        descriptionTextBox.Text = DialogSupport.Text(row, "Description");
        amountNumeric.Value = DialogSupport.Number(DialogSupport.Text(row, "Amount"));
        DialogSupport.SelectChoice(statusComboBox, DialogSupport.Text(row, "Status"));
        DialogSupport.SetDate(datePicker, DialogSupport.Text(row, "InvoiceDate"));
    }

    private void saveButton_Click(object? sender, EventArgs e)
    {
        if (patientComboBox.SelectedItem is not LookupItem { Value: not null })
        {
            DialogSupport.Warn(this, "Patient is required.");
            patientComboBox.Focus();
            return;
        }
        if (descriptionTextBox.Text.Trim().Length == 0)
        {
            DialogSupport.Warn(this, "Description is required.");
            descriptionTextBox.Focus();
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
        Values["Description"] = descriptionTextBox.Text.Trim();
        Values["Amount"] = (double)amountNumeric.Value;
        Values["Status"] = statusComboBox.SelectedItem as string ?? "";
        Values["InvoiceDate"] = datePicker.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (amountNumeric.Value <= 0)
        {
            DialogSupport.Warn(this, "The amount must be greater than zero.");
            amountNumeric.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
