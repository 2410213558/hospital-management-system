using System.Data;
using System.Globalization;
using System.Text;

namespace hospital_mangement_project;

/// <summary>Pick a report, see the table and a bar chart, and export it to CSV.</summary>
public partial class ReportsPage : UserControl, IReloadable
{
    private sealed record Report(string Name, string Sql, bool Chart = true);

    private static readonly Report[] Reports =
    {
        new("Patients by gender", "SELECT Gender, COUNT(*) AS Patients FROM Patients GROUP BY Gender ORDER BY Patients DESC"),
        new("Patients by age group", """
            SELECT CASE WHEN age < 13 THEN 'Child (0-12)' WHEN age < 20 THEN 'Teen (13-19)'
                        WHEN age < 40 THEN 'Adult (20-39)' WHEN age < 60 THEN 'Middle age (40-59)' ELSE 'Senior (60+)' END AS [Age group],
                   COUNT(*) AS Patients
            FROM (SELECT CAST((julianday('now') - julianday(DateOfBirth)) / 365.25 AS INTEGER) AS age FROM Patients)
            GROUP BY [Age group] ORDER BY MIN(age)
            """),
        new("Appointments by status", "SELECT Status, COUNT(*) AS Appointments FROM Appointments GROUP BY Status ORDER BY Appointments DESC"),
        new("Appointments per doctor", "SELECT Doctor, COUNT(*) AS Appointments FROM Appointments GROUP BY Doctor ORDER BY Appointments DESC"),
        new("Revenue by payment status", "SELECT Status, ROUND(SUM(Amount), 2) AS Amount, COUNT(*) AS Invoices FROM Invoices GROUP BY Status ORDER BY Amount DESC"),
        new("Monthly revenue", "SELECT strftime('%Y-%m', InvoiceDate) AS Month, ROUND(SUM(Amount), 2) AS Billed, ROUND(SUM(CASE WHEN Status = 'Paid' THEN Amount ELSE 0 END), 2) AS Collected FROM Invoices GROUP BY Month ORDER BY Month"),
        new("Outstanding bills", "SELECT printf('INV%04d', i.Id) AS Invoice, p.Name AS Patient, i.Description, ROUND(i.Amount, 2) AS Amount, i.Status, strftime('%d/%m/%Y', i.InvoiceDate) AS Date FROM Invoices i JOIN Patients p ON p.Id = i.PatientId WHERE i.Status <> 'Paid' ORDER BY i.InvoiceDate", Chart: false),
        new("Room occupancy", "SELECT RoomType AS [Room type], SUM(Beds) AS Beds, SUM(Occupied) AS Occupied, ROUND(100.0 * SUM(Occupied) / NULLIF(SUM(Beds), 0), 1) AS [Occupancy %] FROM Rooms GROUP BY RoomType ORDER BY [Occupancy %] DESC"),
        new("Staff by role", "SELECT Role, COUNT(*) AS Staff FROM Staff GROUP BY Role ORDER BY Staff DESC"),
        new("Pharmacy alerts (low stock / expired)", "SELECT Name AS Medicine, Category, Stock, strftime('%d/%m/%Y', ExpiryDate) AS Expiry, CASE WHEN ExpiryDate < date('now') THEN 'Expired' ELSE 'Low stock' END AS Alert FROM Medicines WHERE ExpiryDate < date('now') OR Stock < 10 ORDER BY Name", Chart: false),
        new("Top diagnoses", "SELECT Diagnosis, COUNT(*) AS Cases FROM MedicalRecords GROUP BY Diagnosis ORDER BY Cases DESC LIMIT 10")
    };

    private DataTable current = new();

    public ReportsPage()
    {
        InitializeComponent();
        foreach (var report in Reports)
            reportComboBox.Items.Add(report.Name);
        reportComboBox.SelectedIndex = 0;
    }

    public void Reload()
    {
        var report = Reports[reportComboBox.SelectedIndex];
        try
        {
            current = HospitalDatabase.Query(report.Sql);
            reportGrid.DataSource = current;
            summaryLabel.Text = $"{current.Rows.Count} row(s) · generated {DateTime.Now:dd/MM/yyyy HH:mm}";
            chartPanel.Visible = report.Chart && current.Columns.Count >= 2 && current.Rows.Count > 0;
            chartPanel.Invalidate();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"The report could not be generated.\n\n{exception.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void reportComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (reportComboBox.SelectedIndex >= 0 && System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime && Visible)
            Reload();
    }

    private void refreshButton_Click(object? sender, EventArgs e) => Reload();

    private void exportButton_Click(object? sender, EventArgs e) => ExportCsv();

    private void reportGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) => UiStyle.ColorStatus(sender, e);

    private void chartPanel_Resize(object? sender, EventArgs e) => chartPanel.Invalidate();

    private void chartPanel_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Color.White);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        if (current.Rows.Count == 0 || current.Columns.Count < 2 || reportComboBox.SelectedIndex < 0)
            return;

        using var titleFont = new Font("Segoe UI", 12F, FontStyle.Bold);
        using var textFont = new Font("Segoe UI", 9F);
        using var ink = new SolidBrush(UiStyle.Ink);
        using var accent = new SolidBrush(UiStyle.Accent);
        using var track = new SolidBrush(Color.FromArgb(247, 224, 232));
        g.DrawString(Reports[reportComboBox.SelectedIndex].Name, titleFont, ink, 16, 12);

        var values = current.Rows.Cast<DataRow>().Select(r => ToDouble(r[1])).ToList();
        var max = Math.Max(values.Max(), 0.0001);
        var top = 52;
        var rowHeight = Math.Min(44, (chartPanel.Height - top - 12) / Math.Max(current.Rows.Count, 1));
        var labelWidth = 130;
        var barLeft = 16 + labelWidth;
        var barWidth = chartPanel.Width - barLeft - 70;
        for (var i = 0; i < current.Rows.Count; i++)
        {
            var y = top + i * rowHeight;
            var label = Convert.ToString(current.Rows[i][0]) ?? "";
            using var format = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
            g.DrawString(label, textFont, ink, new RectangleF(16, y, labelWidth - 6, rowHeight), format);
            var fill = (float)(barWidth * values[i] / max);
            g.FillRectangle(track, barLeft, y + 8, barWidth, rowHeight - 16);
            g.FillRectangle(accent, barLeft, y + 8, Math.Max(fill, 2), rowHeight - 16);
            g.DrawString(values[i].ToString("0.##", CultureInfo.CurrentCulture), textFont, ink, new RectangleF(barLeft + barWidth + 6, y, 64, rowHeight), format);
        }
    }

    private static double ToDouble(object value) =>
        value is DBNull ? 0 : Convert.ToDouble(value, CultureInfo.InvariantCulture);

    private void ExportCsv()
    {
        if (current.Rows.Count == 0)
        {
            MessageBox.Show(this, "There is nothing to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dialog = new SaveFileDialog
        {
            Filter = "CSV file (*.csv)|*.csv",
            FileName = $"{Reports[reportComboBox.SelectedIndex].Name.Replace(' ', '_').Replace('/', '-')}_{DateTime.Now:yyyyMMdd}.csv"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        var csv = new StringBuilder();
        csv.AppendLine(string.Join(",", current.Columns.Cast<DataColumn>().Select(c => Escape(c.ColumnName))));
        foreach (DataRow row in current.Rows)
            csv.AppendLine(string.Join(",", row.ItemArray.Select(v => Escape(Convert.ToString(v, CultureInfo.InvariantCulture)))));
        try
        {
            File.WriteAllText(dialog.FileName, csv.ToString(), new UTF8Encoding(true));
            MessageBox.Show(this, "Report exported.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"The file could not be written.\n\n{exception.Message}", "Export", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Quotes values, and prefixes formula characters so spreadsheets don't execute them.
    private static string Escape(string? value)
    {
        value ??= "";
        if (value.Length > 0 && "=+-@".Contains(value[0]) && !double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
            value = "'" + value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
