using System.Data;
using System.Globalization;

namespace hospital_mangement_project;

/// <summary>Add / edit dialog for a room.</summary>
public partial class RoomEditForm : Form, IEditDialog
{
    private bool isNew = true;

    public Dictionary<string, object?> Values { get; } = new();

    public RoomEditForm()
    {
        InitializeComponent();
    }

    /// <summary>Fills the controls from an existing row, or leaves them blank for a new record.</summary>
    public void LoadRecord(DataRow? row)
    {
        isNew = row is null;
        Text = isNew ? "Add room" : "Edit room";
        roomNumberTextBox.Text = DialogSupport.Text(row, "RoomNumber");
        DialogSupport.SelectChoice(roomTypeComboBox, DialogSupport.Text(row, "RoomType"));
        bedsNumeric.Value = DialogSupport.Number(DialogSupport.Text(row, "Beds"));
        occupiedNumeric.Value = DialogSupport.Number(DialogSupport.Text(row, "Occupied"));
        DialogSupport.SelectChoice(statusComboBox, DialogSupport.Text(row, "Status"));
    }

    private void saveButton_Click(object? sender, EventArgs e)
    {
        if (roomNumberTextBox.Text.Trim().Length == 0)
        {
            DialogSupport.Warn(this, "Room number is required.");
            roomNumberTextBox.Focus();
            return;
        }
        if (roomTypeComboBox.SelectedItem is null)
        {
            DialogSupport.Warn(this, "Type is required.");
            roomTypeComboBox.Focus();
            return;
        }
        if (statusComboBox.SelectedItem is null)
        {
            DialogSupport.Warn(this, "Status is required.");
            statusComboBox.Focus();
            return;
        }

        Values.Clear();
        Values["RoomNumber"] = roomNumberTextBox.Text.Trim();
        Values["RoomType"] = roomTypeComboBox.SelectedItem as string ?? "";
        Values["Beds"] = (long)bedsNumeric.Value;
        Values["Occupied"] = (long)occupiedNumeric.Value;
        Values["Status"] = statusComboBox.SelectedItem as string ?? "";
        if (occupiedNumeric.Value > bedsNumeric.Value)
        {
            DialogSupport.Warn(this, "Occupied beds cannot exceed the number of beds.");
            occupiedNumeric.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
