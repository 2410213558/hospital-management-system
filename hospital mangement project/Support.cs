using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace hospital_mangement_project;

/// <summary>A page that can (re)load its data from the database when it is shown.</summary>
internal interface IReloadable
{
    void Reload();
}

/// <summary>An add/edit dialog. <see cref="Values"/> is keyed by database column name.</summary>
internal interface IEditDialog : IDisposable
{
    Dictionary<string, object?> Values { get; }
    void LoadRecord(DataRow? row);
    DialogResult ShowDialog(IWin32Window? owner);
}

/// <summary>An item in a lookup drop-down: stores the database value, shows the label.</summary>
internal sealed record LookupItem(object? Value, string Label)
{
    public override string ToString() => Label;
}

/// <summary>Small helpers shared by the edit dialogs.</summary>
internal static class DialogSupport
{
    public static string Text(DataRow? row, string column) =>
        row is not null && row.Table.Columns.Contains(column) && row[column] is not DBNull ? Convert.ToString(row[column]) ?? "" : "";

    public static void SelectChoice(ComboBox box, string value)
    {
        if (value.Length > 0 && !box.Items.Contains(value))
            box.Items.Add(value);
        box.SelectedItem = value.Length > 0 ? value : null;
        if (box.SelectedIndex < 0 && box.Items.Count > 0)
            box.SelectedIndex = 0;
    }

    public static void FillLookup(ComboBox box, string sql, bool optional, string current)
    {
        box.Items.Clear();
        if (optional)
            box.Items.Add(new LookupItem(null, "(none)"));
        foreach (DataRow row in HospitalDatabase.Query(sql).Rows)
            box.Items.Add(new LookupItem(row[0], Convert.ToString(row[1]) ?? ""));
        foreach (LookupItem item in box.Items)
            if (current.Length > 0 && Convert.ToString(item.Value) == current)
                box.SelectedItem = item;
        if (box.SelectedIndex < 0 && optional)
            box.SelectedIndex = 0;
    }

    public static void SetDate(DateTimePicker picker, string value)
    {
        if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
            picker.Value = parsed;
    }

    public static decimal Number(string value) =>
        decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var number) ? number : 0;

    public static void Warn(IWin32Window owner, string message) =>
        MessageBox.Show(owner, message, "Check the details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}

/// <summary>The list / add / edit / delete behaviour shared by every module page.</summary>
internal sealed class CrudController
{
    private readonly Control owner;
    private readonly EntityDefinition entity;
    private readonly DataGridView grid;
    private readonly Label countLabel;
    private readonly Func<IEditDialog> createDialog;

    public CrudController(Control owner, EntityDefinition entity, DataGridView grid, Label countLabel, Func<IEditDialog> createDialog)
    {
        this.owner = owner;
        this.entity = entity;
        this.grid = grid;
        this.countLabel = countLabel;
        this.createDialog = createDialog;
    }

    public void Reload()
    {
        try
        {
            var selected = SelectedId();
            var filter = (grid.DataSource as DataTable)?.DefaultView.RowFilter ?? "";
            var table = HospitalDatabase.Query(entity.ListSql);
            table.DefaultView.RowFilter = filter;
            grid.DataSource = table;
            if (selected is not null)
                foreach (DataGridViewRow row in grid.Rows)
                    if (Convert.ToInt64(row.Cells["Id"].Value) == selected)
                    {
                        row.Selected = true;
                        break;
                    }
            UpdateCount();
        }
        catch (Exception exception)
        {
            MessageBox.Show(owner, $"{entity.Title} could not be loaded.\n\n{exception.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public void Filter(string text)
    {
        UiStyle.ApplyFilter(grid, text);
        UpdateCount();
    }

    public void HideIdColumn()
    {
        if (grid.Columns.Contains("Id"))
            grid.Columns["Id"]!.Visible = false;
    }

    public void Add() => Edit(null);

    public void EditSelected()
    {
        var id = SelectedId();
        if (id is null)
            MessageBox.Show(owner, $"Select a {entity.Singular} first.", entity.Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        else
            Edit(id);
    }

    public void DeleteSelected()
    {
        var id = SelectedId();
        if (id is null)
        {
            MessageBox.Show(owner, $"Select a {entity.Singular} first.", entity.Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (MessageBox.Show(owner, $"Delete the selected {entity.Singular}? This cannot be undone.", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;
        try
        {
            HospitalDatabase.Delete(entity, id.Value);
            Reload();
        }
        catch (Exception exception)
        {
            Fail("deleted", exception);
        }
    }

    private void Edit(long? id)
    {
        DataRow? existing = null;
        if (id is not null)
        {
            existing = HospitalDatabase.GetRow(entity, id.Value);
            if (existing is null)
            {
                Reload();
                return;
            }
        }

        using var dialog = createDialog();
        dialog.LoadRecord(existing);
        if (dialog.ShowDialog(owner.FindForm()) != DialogResult.OK)
            return;
        try
        {
            HospitalDatabase.Save(entity, id, dialog.Values);
            Reload();
        }
        catch (Exception exception)
        {
            Fail("saved", exception);
        }
    }

    private long? SelectedId() =>
        grid.CurrentRow is { } row && grid.Columns.Contains("Id") ? Convert.ToInt64(row.Cells["Id"].Value) : null;

    private void UpdateCount() => countLabel.Text = $"{grid.Rows.Count} shown";

    private void Fail(string action, Exception exception)
    {
        var message = exception is SqliteException { SqliteErrorCode: 19 }
            ? "This record conflicts with existing data (a duplicate value, or other records still depend on it)."
            : exception.Message;
        MessageBox.Show(owner, $"The {entity.Singular} could not be {action}.\n\n{message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
