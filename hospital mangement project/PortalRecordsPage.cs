namespace hospital_mangement_project;

/// <summary>The patient's own medical records (read-only).</summary>
public partial class PortalRecordsPage : UserControl, IReloadable
{
    /// <summary>The logged-in patient. Every query on this page is limited to this id.</summary>
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public long PatientId { get; set; }

    public PortalRecordsPage()
    {
        InitializeComponent();
    }

    public void Reload()
    {
        try
        {
            dataGrid.DataSource = HospitalDatabase.Query("""
                SELECT Id, Diagnosis, Treatment, Notes, strftime('%d/%m/%Y', CreatedAt) AS Date
                FROM MedicalRecords WHERE PatientId = $p ORDER BY CreatedAt DESC, Id DESC
                """, ("$p", PatientId));
            countLabel.Text = $"{dataGrid.Rows.Count} shown";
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
