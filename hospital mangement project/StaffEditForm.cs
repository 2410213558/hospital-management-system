using System.Data;
using System.Globalization;

namespace hospital_mangement_project;

/// <summary>Add / edit dialog for a staff member.</summary>
public partial class StaffEditForm : Form, IEditDialog
{
    private bool isNew = true;

    public Dictionary<string, object?> Values { get; } = new();

    public StaffEditForm()
    {
        InitializeComponent();
    }

    /// <summary>Fills the controls from an existing row, or leaves them blank for a new record.</summary>
    public void LoadRecord(DataRow? row)
    {
        isNew = row is null;
        Text = isNew ? "Add staff member" : "Edit staff member";
        nameTextBox.Text = DialogSupport.Text(row, "Name");
        DialogSupport.SelectChoice(roleComboBox, DialogSupport.Text(row, "Role"));
        departmentTextBox.Text = DialogSupport.Text(row, "Department");
        phoneTextBox.Text = DialogSupport.Text(row, "Phone");
        DialogSupport.SelectChoice(shiftComboBox, DialogSupport.Text(row, "Shift"));
        DialogSupport.SelectChoice(statusComboBox, DialogSupport.Text(row, "Status"));
    }

    private void saveButton_Click(object? sender, EventArgs e)
    {
        if (nameTextBox.Text.Trim().Length == 0)
        {
            DialogSupport.Warn(this, "Full name is required.");
            nameTextBox.Focus();
            return;
        }
        if (roleComboBox.SelectedItem is null)
        {
            DialogSupport.Warn(this, "Role is required.");
            roleComboBox.Focus();
            return;
        }
        if (departmentTextBox.Text.Trim().Length == 0)
        {
            DialogSupport.Warn(this, "Department is required.");
            departmentTextBox.Focus();
            return;
        }
        if (phoneTextBox.Text.Trim().Length == 0)
        {
            DialogSupport.Warn(this, "Phone is required.");
            phoneTextBox.Focus();
            return;
        }
        if (shiftComboBox.SelectedItem is null)
        {
            DialogSupport.Warn(this, "Shift is required.");
            shiftComboBox.Focus();
            return;
        }
        if (statusComboBox.SelectedItem is null)
        {
            DialogSupport.Warn(this, "Status is required.");
            statusComboBox.Focus();
            return;
        }

        Values.Clear();
        Values["Name"] = nameTextBox.Text.Trim();
        Values["Role"] = roleComboBox.SelectedItem as string ?? "";
        Values["Department"] = departmentTextBox.Text.Trim();
        Values["Phone"] = phoneTextBox.Text.Trim();
        Values["Shift"] = shiftComboBox.SelectedItem as string ?? "";
        Values["Status"] = statusComboBox.SelectedItem as string ?? "";

        DialogResult = DialogResult.OK;
        Close();
    }
}
