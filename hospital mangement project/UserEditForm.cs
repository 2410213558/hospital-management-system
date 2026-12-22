using System.Data;
using System.Globalization;

namespace hospital_mangement_project;

/// <summary>Add / edit dialog for a user.</summary>
public partial class UserEditForm : Form, IEditDialog
{
    private bool isNew = true;

    public Dictionary<string, object?> Values { get; } = new();

    public UserEditForm()
    {
        InitializeComponent();
    }

    /// <summary>Fills the controls from an existing row, or leaves them blank for a new record.</summary>
    public void LoadRecord(DataRow? row)
    {
        isNew = row is null;
        Text = isNew ? "Add user" : "Edit user";
        usernameTextBox.Text = DialogSupport.Text(row, "Username");
        DialogSupport.SelectChoice(roleComboBox, DialogSupport.Text(row, "Role"));
        DialogSupport.FillLookup(patientComboBox, "SELECT Id, printf('P%04d', Id) || ' — ' || Name FROM Patients ORDER BY Name", true, DialogSupport.Text(row, "PatientId"));
        passwordTextBox.PlaceholderText = isNew ? "" : "Leave blank to keep the current password";
    }

    private void saveButton_Click(object? sender, EventArgs e)
    {
        if (usernameTextBox.Text.Trim().Length == 0)
        {
            DialogSupport.Warn(this, "Username is required.");
            usernameTextBox.Focus();
            return;
        }
        if (roleComboBox.SelectedItem is null)
        {
            DialogSupport.Warn(this, "Role is required.");
            roleComboBox.Focus();
            return;
        }
        if (passwordTextBox.Text.Length == 0 && isNew)
        {
            DialogSupport.Warn(this, "Password is required.");
            passwordTextBox.Focus();
            return;
        }
        if (passwordTextBox.Text.Length is > 0 and < 6)
        {
            DialogSupport.Warn(this, "The password must be at least 6 characters.");
            passwordTextBox.Focus();
            return;
        }

        Values.Clear();
        Values["Username"] = usernameTextBox.Text.Trim();
        Values["Role"] = roleComboBox.SelectedItem as string ?? "";
        Values["PatientId"] = (patientComboBox.SelectedItem as LookupItem)?.Value;
        Values["Password"] = passwordTextBox.Text;
        if ((roleComboBox.SelectedItem as string) == "Patient" && Values["PatientId"] is null)
        {
            DialogSupport.Warn(this, "Choose the patient record this login belongs to.");
            patientComboBox.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
