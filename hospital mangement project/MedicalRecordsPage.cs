using System.Data;
using Microsoft.Data.Sqlite;

namespace hospital_mangement_project;

/// <summary>List page for medical records: search, add, edit (or double-click a row) and delete.</summary>
public partial class MedicalRecordsPage : UserControl, IReloadable
{
    public MedicalRecordsPage()
    {
        InitializeComponent();
    }

    /// <summary>Loads the medical records from the database into the grid, keeping the search filter and selection.</summary>
    public void Reload()
    {
        try
        {
            var selectedId = GetSelectedId();
            var filter = (dataGrid.DataSource as DataTable)?.DefaultView.RowFilter ?? "";
            var table = HospitalDatabase.Query(Entities.MedicalRecords.ListSql);
            table.DefaultView.RowFilter = filter;
            dataGrid.DataSource = table;
            if (selectedId is not null)
                foreach (DataGridViewRow row in dataGrid.Rows)
                    if (Convert.ToInt64(row.Cells["Id"].Value) == selectedId)
                    {
                        row.Selected = true;
                        break;
                    }
            countLabel.Text = $"{dataGrid.Rows.Count} shown";
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"The medical records could not be loaded.\n\n{exception.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ---- toolbar buttons ----

    /// <summary>"+ Add medical record": opens the empty form and inserts the new row.</summary>
    private void addButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new MedicalRecordEditForm();
        dialog.LoadRecord(null);
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        try
        {
            HospitalDatabase.Save(Entities.MedicalRecords, null, dialog.Values);
            Reload();
        }
        catch (Exception exception)
        {
            ShowError("saved", exception);
        }
    }

    /// <summary>"Edit": opens the selected medical record in the form and updates the row.</summary>
    private void editButton_Click(object? sender, EventArgs e)
    {
        var id = GetSelectedId();
        if (id is null)
        {
            MessageBox.Show(this, "Select a medical record first.", "Medical Records", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var row = HospitalDatabase.GetRow(Entities.MedicalRecords, id.Value);
        if (row is null)
        {
            Reload();
            return;
        }

        using var dialog = new MedicalRecordEditForm();
        dialog.LoadRecord(row);
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        try
        {
            HospitalDatabase.Save(Entities.MedicalRecords, id, dialog.Values);
            Reload();
        }
        catch (Exception exception)
        {
            ShowError("saved", exception);
        }
    }

    /// <summary>"Delete": asks for confirmation, then deletes the selected medical record.</summary>
    private void deleteButton_Click(object? sender, EventArgs e)
    {
        var id = GetSelectedId();
        if (id is null)
        {
            MessageBox.Show(this, "Select a medical record first.", "Medical Records", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show(this, "Delete the selected medical record? This cannot be undone.", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;

        try
        {
            HospitalDatabase.Delete(Entities.MedicalRecords, id.Value);
            Reload();
        }
        catch (Exception exception)
        {
            ShowError("deleted", exception);
        }
    }

    // ---- search box and grid ----

    private void searchTextBox_TextChanged(object? sender, EventArgs e)
    {
        UiStyle.ApplyFilter(dataGrid, searchTextBox.Text);
        countLabel.Text = $"{dataGrid.Rows.Count} shown";
    }

    /// <summary>Double-clicking a row does the same as the Edit button.</summary>
    private void dataGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            editButton_Click(sender, EventArgs.Empty);
    }

    private void dataGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) => UiStyle.ColorStatus(sender, e);

    /// <summary>The Id column is needed to find the row but is not shown.</summary>
    private void dataGrid_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        if (dataGrid.Columns.Contains("Id"))
            dataGrid.Columns["Id"]!.Visible = false;
    }

    // ---- helpers ----

    private long? GetSelectedId() =>
        dataGrid.CurrentRow is { } row && dataGrid.Columns.Contains("Id") ? Convert.ToInt64(row.Cells["Id"].Value) : null;

    private void ShowError(string action, Exception exception)
    {
        var message = exception is SqliteException { SqliteErrorCode: 19 }
            ? "This record conflicts with existing data (a duplicate value, or other records still depend on it)."
            : exception.Message;
        MessageBox.Show(this, $"The medical record could not be {action}.\n\n{message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
