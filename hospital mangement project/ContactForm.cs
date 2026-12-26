using System.Data;
using System.Globalization;

namespace hospital_mangement_project;

/// <summary>Add / edit dialog for a contact details.</summary>
public partial class ContactForm : Form, IEditDialog
{
    private bool isNew = true;

    public Dictionary<string, object?> Values { get; } = new();

    public ContactForm()
    {
        InitializeComponent();
    }

    /// <summary>Fills the controls from an existing row, or leaves them blank for a new record.</summary>
    public void LoadRecord(DataRow? row)
    {
        isNew = row is null;
        Text = isNew ? "Edit contact details" : "Edit contact details";
        phoneTextBox.Text = DialogSupport.Text(row, "Phone");
        addressTextBox.Text = DialogSupport.Text(row, "Address");
    }

    private void saveButton_Click(object? sender, EventArgs e)
    {
        if (phoneTextBox.Text.Trim().Length == 0)
        {
            DialogSupport.Warn(this, "Enter phone number.");
            phoneTextBox.Focus();
            return;
        }

        Values.Clear();
        Values["Phone"] = phoneTextBox.Text.Trim();
        Values["Address"] = addressTextBox.Text.Trim();

        DialogResult = DialogResult.OK;
        Close();
    }
}
