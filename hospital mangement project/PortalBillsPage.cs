namespace hospital_mangement_project;

/// <summary>The patient's own invoices (read-only) with the outstanding total.</summary>
public partial class PortalBillsPage : UserControl, IReloadable
{
    /// <summary>The logged-in patient. Every query on this page is limited to this id.</summary>
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public long PatientId { get; set; }

    public PortalBillsPage()
    {
        InitializeComponent();
    }

    public void Reload()
    {
        try
        {
            dataGrid.DataSource = HospitalDatabase.Query("""
                SELECT Id, printf('INV%04d', Id) AS Invoice, Description, printf('%.2f', Amount) AS Amount, Status,
                       strftime('%d/%m/%Y', InvoiceDate) AS Date
                FROM Invoices WHERE PatientId = $p ORDER BY InvoiceDate DESC, Id DESC
                """, ("$p", PatientId));
            countLabel.Text = $"{dataGrid.Rows.Count} shown";
            var due = HospitalDatabase.Query("SELECT COALESCE(SUM(Amount), 0) FROM Invoices WHERE PatientId = $p AND Status <> 'Paid'", ("$p", PatientId));
            totalLabel.Text = $"Outstanding (unpaid and partially paid invoices): {Convert.ToDouble(due.Rows[0][0]):N2}";
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"Your data could not be loaded.\n\n{exception.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void searchTextBox_TextChanged(object? sender, EventArgs e)
    {
        UiStyle.ApplyFilter(dataGrid, searchTextBox.Text);
        countLabel.Text = $"{dataGrid.Rows.Count} shown";
    }

    private void dataGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) => UiStyle.ColorStatus(sender, e);

    private void dataGrid_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        if (dataGrid.Columns.Contains("Id"))
            dataGrid.Columns["Id"]!.Visible = false;
    }
}
