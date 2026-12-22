namespace hospital_mangement_project;

internal static class UiStyle
{
    public static readonly Color Ink = Color.FromArgb(25, 38, 63);
    public static readonly Color Accent = Color.FromArgb(146, 12, 52);
    public static readonly Color Muted = Color.FromArgb(111, 121, 139);

    /// <summary>Colours well-known status words so they stand out in grids.</summary>
    public static void ColorStatus(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.Value is not string text || e.CellStyle is null)
            return;
        switch (text)
        {
            case "Paid" or "Active" or "Available" or "Confirmed" or "Completed" or "OK":
                e.CellStyle.ForeColor = Color.FromArgb(22, 120, 70);
                break;
            case "Unpaid" or "Cancelled" or "Expired" or "Low stock" or "Inactive" or "Full" or "Off duty":
                e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                break;
            case "Pending" or "Partial" or "On leave" or "Maintenance" or "Scheduled":
                e.CellStyle.ForeColor = Color.FromArgb(180, 100, 0);
                break;
        }
    }

    public static void ApplyFilter(DataGridView grid, string text)
    {
        if (grid.DataSource is not System.Data.DataTable table)
            return;
        text = text.Trim();
        if (text.Length == 0)
        {
            table.DefaultView.RowFilter = "";
            return;
        }
        var escaped = text.Replace("'", "''");
        foreach (var special in new[] { "[", "%", "*" })
            escaped = escaped.Replace(special, "[" + special + "]");
        var clauses = table.Columns.Cast<System.Data.DataColumn>()
            .Where(c => c.ColumnName != "Id")
            .Select(c => $"Convert([{c.ColumnName}], 'System.String') LIKE '%{escaped}%'");
        table.DefaultView.RowFilter = string.Join(" OR ", clauses);
    }
}
