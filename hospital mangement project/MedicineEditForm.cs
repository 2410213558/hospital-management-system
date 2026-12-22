using System.Data;
using System.Globalization;

namespace hospital_mangement_project;

/// <summary>Add / edit dialog for a medicine.</summary>
public partial class MedicineEditForm : Form, IEditDialog
{
    private bool isNew = true;

    public Dictionary<string, object?> Values { get; } = new();

    public MedicineEditForm()
    {
        InitializeComponent();
    }

    /// <summary>Fills the controls from an existing row, or leaves them blank for a new record.</summary>
    public void LoadRecord(DataRow? row)
    {
        isNew = row is null;
        Text = isNew ? "Add medicine" : "Edit medicine";
        nameTextBox.Text = DialogSupport.Text(row, "Name");
        categoryTextBox.Text = DialogSupport.Text(row, "Category");
        stockNumeric.Value = DialogSupport.Number(DialogSupport.Text(row, "Stock"));
        unitPriceNumeric.Value = DialogSupport.Number(DialogSupport.Text(row, "UnitPrice"));
        DialogSupport.SetDate(expiryPicker, DialogSupport.Text(row, "ExpiryDate"));
    }

    private void saveButton_Click(object? sender, EventArgs e)
    {
        if (nameTextBox.Text.Trim().Length == 0)
        {
            DialogSupport.Warn(this, "Medicine is required.");
            nameTextBox.Focus();
            return;
        }
        if (categoryTextBox.Text.Trim().Length == 0)
        {
            DialogSupport.Warn(this, "Category is required.");
            categoryTextBox.Focus();
            return;
        }

        Values.Clear();
        Values["Name"] = nameTextBox.Text.Trim();
        Values["Category"] = categoryTextBox.Text.Trim();
        Values["Stock"] = (long)stockNumeric.Value;
        Values["UnitPrice"] = (double)unitPriceNumeric.Value;
        Values["ExpiryDate"] = expiryPicker.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        DialogResult = DialogResult.OK;
        Close();
    }
}
