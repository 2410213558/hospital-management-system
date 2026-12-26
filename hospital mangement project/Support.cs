using System.Data;
using System.Globalization;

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
