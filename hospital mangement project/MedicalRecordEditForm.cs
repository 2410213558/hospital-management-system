using System.Data;
using System.Globalization;

namespace hospital_mangement_project;

/// <summary>Add / edit dialog for a medical record.</summary>
public partial class MedicalRecordEditForm : Form, IEditDialog
{
    private bool isNew = true;

    public Dictionary<string, object?> Values { get; } = new();

    public MedicalRecordEditForm()
    {
        InitializeComponent();
    }

    /// <summary>Fills the controls from an existing row, or leaves them blank for a new record.</summary>
    public void LoadRecord(DataRow? row)
    {
        isNew = row is null;
        Text = isNew ? "Add medical record" : "Edit medical record";
        DialogSupport.FillLookup(patientComboBox, "SELECT Id, printf('P%04d', Id) || ' — ' || Name FROM Patients ORDER BY Name", false, DialogSupport.Text(row, "PatientId"));
        diagnosisTextBox.Text = DialogSupport.Text(row, "Diagnosis");
        treatmentTextBox.Text = DialogSupport.Text(row, "Treatment");
        notesTextBox.Text = DialogSupport.Text(row, "Notes");
        DialogSupport.SetDate(datePicker, DialogSupport.Text(row, "CreatedAt"));
    }

    private void saveButton_Click(object? sender, EventArgs e)
    {
        if (patientComboBox.SelectedItem is not LookupItem { Value: not null })
        {
            DialogSupport.Warn(this, "Patient is required.");
            patientComboBox.Focus();
            return;
        }
        if (diagnosisTextBox.Text.Trim().Length == 0)
        {
            DialogSupport.Warn(this, "Diagnosis is required.");
            diagnosisTextBox.Focus();
            return;
        }
        if (treatmentTextBox.Text.Trim().Length == 0)
        {
            DialogSupport.Warn(this, "Treatment is required.");
            treatmentTextBox.Focus();
            return;
        }

        Values.Clear();
        Values["PatientId"] = (patientComboBox.SelectedItem as LookupItem)?.Value;
        Values["Diagnosis"] = diagnosisTextBox.Text.Trim();
        Values["Treatment"] = treatmentTextBox.Text.Trim();
        Values["Notes"] = notesTextBox.Text.Trim();
        Values["CreatedAt"] = datePicker.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        DialogResult = DialogResult.OK;
        Close();
    }
}
