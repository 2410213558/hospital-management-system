namespace hospital_mangement_project;

/// <summary>The patient's own details; they can update their phone and address.</summary>
public partial class PortalProfilePage : UserControl, IReloadable
{
    /// <summary>The logged-in patient. Every query on this page is limited to this id.</summary>
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public long PatientId { get; set; }

    public PortalProfilePage()
    {
        InitializeComponent();
    }

    public void Reload()
    {
        var row = HospitalDatabase.GetRow(Entities.Patients, PatientId);
        if (row is null)
        {
            profileLabel.Text = "Your patient record could not be found. Please contact the hospital.";
            return;
        }
        string Value(string column) => DialogSupport.Text(row, column) is { Length: > 0 } text ? text : "—";
        var dob = DateTime.TryParse(DialogSupport.Text(row, "DateOfBirth"), System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var parsed)
            ? parsed.ToString("dd/MM/yyyy") : "—";
        profileLabel.Text = $"Patient ID:   P{PatientId:0000}\nName:   {Value("Name")}\nGender:   {Value("Gender")}\nDate of birth:   {dob}\n" +
                            $"Blood group:   {Value("BloodGroup")}\nPhone:   {Value("Phone")}\nAddress:   {Value("Address")}";
    }

    private void editContactButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new ContactForm();
        dialog.LoadRecord(HospitalDatabase.GetRow(Entities.Patients, PatientId));
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
            return;
        try
        {
            HospitalDatabase.UpdateContact(PatientId, Convert.ToString(dialog.Values["Phone"])!, Convert.ToString(dialog.Values["Address"])!);
            Reload();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"Your details could not be saved.\n\n{exception.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
