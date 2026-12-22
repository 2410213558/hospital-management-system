using System.Data;
using System.Globalization;

namespace hospital_mangement_project;

/// <summary>Add / edit dialog for a patient.</summary>
public partial class PatientEditForm : Form, IEditDialog
{
    private bool isNew = true;

    public Dictionary<string, object?> Values { get; } = new();

    public PatientEditForm()
    {
        InitializeComponent();
    }

    /// <summary>Fills the controls from an existing row, or leaves them blank for a new record.</summary>
    public void LoadRecord(DataRow? row)
    {
        isNew = row is null;
        Text = isNew ? "Add patient" : "Edit patient";
        nameTextBox.Text = DialogSupport.Text(row, "Name");
        DialogSupport.SelectChoice(genderComboBox, DialogSupport.Text(row, "Gender"));
        DialogSupport.SetDate(dateOfBirthPicker, DialogSupport.Text(row, "DateOfBirth"));
        phoneTextBox.Text = DialogSupport.Text(row, "Phone");
        DialogSupport.SelectChoice(bloodGroupComboBox, DialogSupport.Text(row, "BloodGroup"));
        addressTextBox.Text = DialogSupport.Text(row, "Address");
    }

    private void saveButton_Click(object? sender, EventArgs e)
    {
        if (nameTextBox.Text.Trim().Length == 0)
        {
            DialogSupport.Warn(this, "Full name is required.");
            nameTextBox.Focus();
            return;
        }
        if (genderComboBox.SelectedItem is null)
        {
            DialogSupport.Warn(this, "Gender is required.");
            genderComboBox.Focus();
            return;
        }
        if (phoneTextBox.Text.Trim().Length == 0)
        {
            DialogSupport.Warn(this, "Phone is required.");
            phoneTextBox.Focus();
            return;
        }

        Values.Clear();
        Values["Name"] = nameTextBox.Text.Trim();
        Values["Gender"] = genderComboBox.SelectedItem as string ?? "";
        Values["DateOfBirth"] = dateOfBirthPicker.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        Values["Phone"] = phoneTextBox.Text.Trim();
        Values["BloodGroup"] = bloodGroupComboBox.SelectedItem as string ?? "";
        Values["Address"] = addressTextBox.Text.Trim();

        DialogResult = DialogResult.OK;
        Close();
    }
}
