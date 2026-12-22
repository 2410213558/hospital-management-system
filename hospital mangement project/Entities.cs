namespace hospital_mangement_project;

internal enum FieldKind { Text, Multiline, Date, Time, Integer, Money, Choice, Lookup, Password }

/// <param name="Column">Database column (or "Password" for the Users form).</param>
/// <param name="LookupSql">For Lookup fields: SELECT value, label FROM ...</param>
internal sealed record Field(
    string Column,
    string Label,
    FieldKind Kind,
    bool Required = true,
    string[]? Choices = null,
    string? LookupSql = null);

/// <param name="ListSql">Must return the row Id as the first column (it is hidden in the grid).</param>
/// <param name="Roles">Roles allowed to open the page.</param>
internal sealed record EntityDefinition(
    string Title,
    string Singular,
    string Table,
    string Icon,
    string[] Roles,
    Field[] Fields,
    string ListSql);

internal static class Entities
{
    private static readonly string[] All = { "Admin", "Doctor", "Staff" };
    private static readonly string[] AdminOnly = { "Admin" };
    private static readonly string[] Clinical = { "Admin", "Doctor", "Staff" };
    private static readonly string[] Operations = { "Admin", "Staff" };

    public static readonly EntityDefinition Patients = new(
        "Patients", "patient", "Patients", "☺", Clinical,
        new[]
        {
            new Field("Name", "Full name", FieldKind.Text),
            new Field("Gender", "Gender", FieldKind.Choice, Choices: new[] { "Female", "Male", "Other" }),
            new Field("DateOfBirth", "Date of birth", FieldKind.Date),
            new Field("Phone", "Phone", FieldKind.Text),
            new Field("BloodGroup", "Blood group", FieldKind.Choice, Required: false, Choices: new[] { "Unknown", "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" }),
            new Field("Address", "Address", FieldKind.Multiline, Required: false)
        },
        """
        SELECT Id, printf('P%04d', Id) AS [Patient ID], Name, Gender,
               strftime('%d/%m/%Y', DateOfBirth) AS [Date of birth], Phone,
               BloodGroup AS [Blood group], Address
        FROM Patients ORDER BY Id
        """);

    public static readonly EntityDefinition Doctors = new(
        "Doctors", "doctor", "Doctors", "✚", Clinical,
        new[]
        {
            new Field("Name", "Full name", FieldKind.Text),
            new Field("Specialty", "Specialty", FieldKind.Choice, Choices: new[] { "General Medicine", "Cardiology", "Pediatrics", "Neurology", "Orthopedics", "Dermatology", "Gynecology", "Surgery", "Radiology", "Psychiatry" }),
            new Field("Phone", "Phone", FieldKind.Text),
            new Field("Email", "Email", FieldKind.Text),
            new Field("Status", "Status", FieldKind.Choice, Choices: new[] { "Available", "On leave", "Off duty" })
        },
        """
        SELECT Id, printf('D%03d', Id) AS [Doctor ID], Name, Specialty, Phone, Email, Status
        FROM Doctors ORDER BY Id
        """);

    public static readonly EntityDefinition Appointments = new(
        "Appointments", "appointment", "Appointments", "🗓", Clinical,
        new[]
        {
            new Field("PatientId", "Patient", FieldKind.Lookup, LookupSql: "SELECT Id, printf('P%04d', Id) || ' — ' || Name FROM Patients ORDER BY Name"),
            new Field("Doctor", "Doctor", FieldKind.Lookup, LookupSql: "SELECT Name, Name || ' — ' || Specialty FROM Doctors ORDER BY Name"),
            new Field("AppointmentDate", "Date", FieldKind.Date),
            new Field("AppointmentTime", "Time", FieldKind.Time),
            new Field("Status", "Status", FieldKind.Choice, Choices: new[] { "Scheduled", "Confirmed", "Pending", "Completed", "Cancelled" })
        },
        """
        SELECT a.Id, printf('A%03d', a.Id) AS [Appointment ID], p.Name AS Patient, a.Doctor,
               strftime('%d/%m/%Y', a.AppointmentDate) AS Date, a.AppointmentTime AS Time, a.Status
        FROM Appointments a JOIN Patients p ON p.Id = a.PatientId
        ORDER BY a.AppointmentDate DESC, a.AppointmentTime DESC
        """);

    public static readonly EntityDefinition MedicalRecords = new(
        "Medical Records", "medical record", "MedicalRecords", "☰", new[] { "Admin", "Doctor" },
        new[]
        {
            new Field("PatientId", "Patient", FieldKind.Lookup, LookupSql: "SELECT Id, printf('P%04d', Id) || ' — ' || Name FROM Patients ORDER BY Name"),
            new Field("Diagnosis", "Diagnosis", FieldKind.Text),
            new Field("Treatment", "Treatment", FieldKind.Multiline),
            new Field("Notes", "Notes", FieldKind.Multiline, Required: false),
            new Field("CreatedAt", "Date", FieldKind.Date)
        },
        """
        SELECT m.Id, printf('P%04d', p.Id) AS [Patient ID], p.Name AS Patient, m.Diagnosis, m.Treatment, m.Notes,
               strftime('%d/%m/%Y', m.CreatedAt) AS Created
        FROM MedicalRecords m JOIN Patients p ON p.Id = m.PatientId
        ORDER BY m.CreatedAt DESC, m.Id DESC
        """);

    public static readonly EntityDefinition Staff = new(
        "Staff", "staff member", "Staff", "☷", Operations,
        new[]
        {
            new Field("Name", "Full name", FieldKind.Text),
            new Field("Role", "Role", FieldKind.Choice, Choices: new[] { "Nurse", "Receptionist", "Pharmacist", "Lab technician", "Cleaner", "Security", "Other" }),
            new Field("Department", "Department", FieldKind.Text),
            new Field("Phone", "Phone", FieldKind.Text),
            new Field("Shift", "Shift", FieldKind.Choice, Choices: new[] { "Morning", "Evening", "Night" }),
            new Field("Status", "Status", FieldKind.Choice, Choices: new[] { "Active", "On leave", "Inactive" })
        },
        """
        SELECT Id, printf('S%03d', Id) AS [Staff ID], Name, Role, Department, Phone, Shift, Status
        FROM Staff ORDER BY Id
        """);

    public static readonly EntityDefinition Invoices = new(
        "Billing", "invoice", "Invoices", "$", Operations,
        new[]
        {
            new Field("PatientId", "Patient", FieldKind.Lookup, LookupSql: "SELECT Id, printf('P%04d', Id) || ' — ' || Name FROM Patients ORDER BY Name"),
            new Field("Description", "Description", FieldKind.Text),
            new Field("Amount", "Amount", FieldKind.Money),
            new Field("Status", "Status", FieldKind.Choice, Choices: new[] { "Unpaid", "Partial", "Paid" }),
            new Field("InvoiceDate", "Date", FieldKind.Date)
        },
        """
        SELECT i.Id, printf('INV%04d', i.Id) AS [Invoice], p.Name AS Patient, i.Description,
               printf('%.2f', i.Amount) AS Amount, i.Status, strftime('%d/%m/%Y', i.InvoiceDate) AS Date
        FROM Invoices i JOIN Patients p ON p.Id = i.PatientId
        ORDER BY i.InvoiceDate DESC, i.Id DESC
        """);

    public static readonly EntityDefinition Medicines = new(
        "Pharmacy", "medicine", "Medicines", "℞", Operations,
        new[]
        {
            new Field("Name", "Medicine", FieldKind.Text),
            new Field("Category", "Category", FieldKind.Text),
            new Field("Stock", "Stock", FieldKind.Integer),
            new Field("UnitPrice", "Unit price", FieldKind.Money),
            new Field("ExpiryDate", "Expiry date", FieldKind.Date)
        },
        """
        SELECT Id, Name AS Medicine, Category, Stock, printf('%.2f', UnitPrice) AS [Unit price],
               strftime('%d/%m/%Y', ExpiryDate) AS Expiry,
               CASE WHEN ExpiryDate < date('now') THEN 'Expired'
                    WHEN Stock < 10 THEN 'Low stock' ELSE 'OK' END AS Alert
        FROM Medicines ORDER BY Name
        """);

    public static readonly EntityDefinition Rooms = new(
        "Rooms & Beds", "room", "Rooms", "⌂", Operations,
        new[]
        {
            new Field("RoomNumber", "Room number", FieldKind.Text),
            new Field("RoomType", "Type", FieldKind.Choice, Choices: new[] { "General ward", "Private", "ICU", "Emergency", "Operating theatre" }),
            new Field("Beds", "Beds", FieldKind.Integer),
            new Field("Occupied", "Occupied beds", FieldKind.Integer),
            new Field("Status", "Status", FieldKind.Choice, Choices: new[] { "Available", "Full", "Maintenance" })
        },
        """
        SELECT Id, RoomNumber AS Room, RoomType AS Type, Beds, Occupied, Beds - Occupied AS Free, Status
        FROM Rooms ORDER BY RoomNumber
        """);

    public static readonly EntityDefinition Users = new(
        "Users", "user", "Users", "⚙", AdminOnly,
        new[]
        {
            new Field("Username", "Username", FieldKind.Text),
            new Field("Role", "Role", FieldKind.Choice, Choices: new[] { "Admin", "Doctor", "Staff", "Patient" }),
            new Field("PatientId", "Linked patient (Patient role)", FieldKind.Lookup, Required: false, LookupSql: "SELECT Id, printf('P%04d', Id) || ' — ' || Name FROM Patients ORDER BY Name"),
            new Field("Password", "Password", FieldKind.Password)
        },
        """
        SELECT u.Id, u.Username, u.Role, p.Name AS [Linked patient]
        FROM Users u LEFT JOIN Patients p ON p.Id = u.PatientId ORDER BY u.Username
        """);

    public static bool CanOpen(EntityDefinition entity, string role) => entity.Roles.Contains(role);
}
