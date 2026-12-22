using System.Data;
using System.Globalization;

namespace hospital_mangement_project;

/// <summary>Add / edit dialog for a doctor.</summary>
public partial class DoctorEditForm : Form, IEditDialog
{
    private bool isNew = true;

    public Dictionary<string, object?> Values { get; } = new();

    public DoctorEditForm()
    {
        InitializeComponent();
    }

    /// <summary>Fills the controls from an existing row, or leaves them blank for a new record.</summary>
    public void LoadRecord(DataRow? row)
    {
        isNew = row is null;
        Text = isNew ? "Add doctor" : "Edit doctor";
        nameTextBox.Text = DialogSupport.Text(row, "Name");
        DialogSupport.SelectChoice(specialtyComboBox, DialogSupport.Text(row, "Specialty"));
        phoneTextBox.Text = DialogSupport.Text(row, "Phone");
        emailTextBox.Text = DialogSupport.Text(row, "Email");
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
        if (specialtyComboBox.SelectedItem is null)
        {
            DialogSupport.Warn(this, "Specialty is required.");
            specialtyComboBox.Focus();
            return;
        }
        if (phoneTextBox.Text.Trim().Length == 0)
        {
            DialogSupport.Warn(this, "Phone is required.");
            phoneTextBox.Focus();
            return;
        }
        if (emailTextBox.Text.Trim().Length == 0)
        {
            DialogSupport.Warn(this, "Email is required.");
            emailTextBox.Focus();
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
        Values["Specialty"] = specialtyComboBox.SelectedItem as string ?? "";
        Values["Phone"] = phoneTextBox.Text.Trim();
        Values["Email"] = emailTextBox.Text.Trim();
        Values["Status"] = statusComboBox.SelectedItem as string ?? "";

        DialogResult = DialogResult.OK;
        Close();
    }
}
