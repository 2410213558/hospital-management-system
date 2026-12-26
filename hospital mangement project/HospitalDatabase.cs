using System.Data;
using System.Security.Cryptography;
using Microsoft.Data.Sqlite;

namespace hospital_mangement_project;

internal static partial class HospitalDatabase
{
    private static readonly string DatabasePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "HospitalManagementSystem",
        "hospital.db");

    private static string ConnectionString => new SqliteConnectionStringBuilder
    {
        DataSource = DatabasePath,
        ForeignKeys = true
    }.ToString();

    public static void Initialize()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(DatabasePath)!);
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using (var command = connection.CreateCommand())
        {
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    PasswordSalt BLOB NOT NULL,
                    PasswordHash BLOB NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Patients (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Gender TEXT NOT NULL,
                    DateOfBirth TEXT NOT NULL,
                    Phone TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Appointments (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    PatientId INTEGER NOT NULL REFERENCES Patients(Id),
                    Doctor TEXT NOT NULL,
                    AppointmentDate TEXT NOT NULL,
                    AppointmentTime TEXT NOT NULL,
                    Status TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS MedicalRecords (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    PatientId INTEGER NOT NULL REFERENCES Patients(Id),
                    Diagnosis TEXT NOT NULL,
                    Treatment TEXT NOT NULL,
                    Notes TEXT NOT NULL,
                    CreatedAt TEXT NOT NULL
                );
                """;
            command.ExecuteNonQuery();
        }

        MigrateAndExtend(connection);
        SeedDemoData(connection);
        SeedExtendedData(connection);
    }

    public static bool Authenticate(string username, string password)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT PasswordSalt, PasswordHash FROM Users WHERE Username = $username COLLATE NOCASE";
        command.Parameters.AddWithValue("$username", username.Trim());
        using var reader = command.ExecuteReader();
        if (!reader.Read())
            return false;

        var salt = (byte[])reader["PasswordSalt"];
        var expectedHash = (byte[])reader["PasswordHash"];
        var actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 120_000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }

    public static DataTable GetPatients()
    {
        return ReadTable("""
            SELECT printf('P%04d', Id) AS [Patient ID], Name, Gender,
                   strftime('%m/%d/%Y', DateOfBirth) AS [Date of birth], Phone
            FROM Patients ORDER BY Id;
            """);
    }

    public static DataTable GetAppointments()
    {
        return ReadTable("""
            SELECT printf('A%03d', a.Id) AS [Appointment ID], p.Name AS Patient,
                   a.Doctor, strftime('%d/%m/%Y', a.AppointmentDate) AS Date,
                   a.AppointmentTime AS Time, a.Status
            FROM Appointments a JOIN Patients p ON p.Id = a.PatientId
            ORDER BY a.AppointmentDate, a.AppointmentTime;
            """);
    }

    public static DataTable GetMedicalRecords()
    {
        return ReadTable("""
            SELECT printf('P%04d', p.Id) AS [Patient ID], p.Name AS Patient,
                   m.Diagnosis, m.Treatment, m.Notes,
                   strftime('%d/%m/%Y', m.CreatedAt) AS [Created]
            FROM MedicalRecords m JOIN Patients p ON p.Id = m.PatientId
            ORDER BY m.CreatedAt DESC;
            """);
    }

    public static (int Patients, int Doctors, int Appointments, int Records) GetCounts()
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT (SELECT COUNT(*) FROM Patients),
                   (SELECT COUNT(DISTINCT Doctor) FROM Appointments),
                   (SELECT COUNT(*) FROM Appointments),
                   (SELECT COUNT(*) FROM MedicalRecords);
            """;
        using var reader = command.ExecuteReader();
        reader.Read();
        return (reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetInt32(3));
    }

    public static void AddPatient(string name, string gender, DateTime dateOfBirth, string phone)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Patients (Name, Gender, DateOfBirth, Phone) VALUES ($name, $gender, $dob, $phone)";
        command.Parameters.AddWithValue("$name", name.Trim());
        command.Parameters.AddWithValue("$gender", gender);
        command.Parameters.AddWithValue("$dob", dateOfBirth.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("$phone", phone.Trim());
        command.ExecuteNonQuery();
    }

    // ---------------------------------------------------------------- Patients (CRUD)

    public static DataRow? GetPatient(long id) => QueryRow("SELECT * FROM Patients WHERE Id = $id", ("$id", id));

    public static void UpdatePatient(long id, string name, string gender, DateTime dateOfBirth, string phone)
    {
        Execute("UPDATE Patients SET Name = $name, Gender = $gender, DateOfBirth = $dob, Phone = $phone WHERE Id = $id",
            ("$id", id), ("$name", name.Trim()), ("$gender", gender), ("$dob", dateOfBirth.ToString("yyyy-MM-dd")), ("$phone", phone.Trim()));
    }

    /// <summary>Fails (foreign key) while the patient still has appointments, records or invoices.</summary>
    public static void DeletePatient(long id) => Execute("DELETE FROM Patients WHERE Id = $id", ("$id", id));

    // ---------------------------------------------------------------- Appointments (CRUD)

    public static void AddAppointment(long patientId, string doctor, DateTime date, string time, string status)
    {
        Execute("INSERT INTO Appointments (PatientId, Doctor, AppointmentDate, AppointmentTime, Status) VALUES ($p, $doctor, $date, $time, $status)",
            ("$p", patientId), ("$doctor", doctor), ("$date", date.ToString("yyyy-MM-dd")), ("$time", time), ("$status", status));
    }

    public static DataRow? GetAppointment(long id) => QueryRow("SELECT * FROM Appointments WHERE Id = $id", ("$id", id));

    public static void UpdateAppointment(long id, long patientId, string doctor, DateTime date, string time, string status)
    {
        Execute("UPDATE Appointments SET PatientId = $p, Doctor = $doctor, AppointmentDate = $date, AppointmentTime = $time, Status = $status WHERE Id = $id",
            ("$id", id), ("$p", patientId), ("$doctor", doctor), ("$date", date.ToString("yyyy-MM-dd")), ("$time", time), ("$status", status));
    }

    public static void DeleteAppointment(long id) => Execute("DELETE FROM Appointments WHERE Id = $id", ("$id", id));

    // ---------------------------------------------------------------- Medical records (CRUD)

    public static void AddMedicalRecord(long patientId, string diagnosis, string treatment, string notes, DateTime date)
    {
        Execute("INSERT INTO MedicalRecords (PatientId, Diagnosis, Treatment, Notes, CreatedAt) VALUES ($p, $diagnosis, $treatment, $notes, $date)",
            ("$p", patientId), ("$diagnosis", diagnosis), ("$treatment", treatment), ("$notes", notes), ("$date", date.ToString("yyyy-MM-dd")));
    }

    public static DataRow? GetMedicalRecord(long id) => QueryRow("SELECT * FROM MedicalRecords WHERE Id = $id", ("$id", id));

    public static void UpdateMedicalRecord(long id, long patientId, string diagnosis, string treatment, string notes, DateTime date)
    {
        Execute("UPDATE MedicalRecords SET PatientId = $p, Diagnosis = $diagnosis, Treatment = $treatment, Notes = $notes, CreatedAt = $date WHERE Id = $id",
            ("$id", id), ("$p", patientId), ("$diagnosis", diagnosis), ("$treatment", treatment), ("$notes", notes), ("$date", date.ToString("yyyy-MM-dd")));
    }

    public static void DeleteMedicalRecord(long id) => Execute("DELETE FROM MedicalRecords WHERE Id = $id", ("$id", id));

    // ---------------------------------------------------------------- helpers

    private static void Execute(string sql, params (string Name, object Value)[] parameters)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value);
        command.ExecuteNonQuery();
    }

    private static DataRow? QueryRow(string sql, params (string Name, object? Value)[] parameters)
    {
        var table = Query(sql, parameters);
        return table.Rows.Count == 0 ? null : table.Rows[0];
    }

    private static DataTable ReadTable(string sql)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();
        var table = new DataTable();
        for (var i = 0; i < reader.FieldCount; i++)
            table.Columns.Add(reader.GetName(i), typeof(object));
        while (reader.Read())
        {
            var row = table.NewRow();
            for (var i = 0; i < reader.FieldCount; i++)
                row[i] = reader.IsDBNull(i) ? DBNull.Value : reader.GetValue(i);
            table.Rows.Add(row);
        }
        return table;
    }

    private static void SeedDemoData(SqliteConnection connection)
    {
        using (var userCount = connection.CreateCommand())
        {
            userCount.CommandText = "SELECT COUNT(*) FROM Users";
            if (Convert.ToInt64(userCount.ExecuteScalar()) == 0)
            {
                var salt = RandomNumberGenerator.GetBytes(16);
                var hash = Rfc2898DeriveBytes.Pbkdf2("admin123", salt, 120_000, HashAlgorithmName.SHA256, 32);
                using var addUser = connection.CreateCommand();
                addUser.CommandText = "INSERT INTO Users (Username, PasswordSalt, PasswordHash) VALUES ('admin', $salt, $hash)";
                addUser.Parameters.AddWithValue("$salt", salt);
                addUser.Parameters.AddWithValue("$hash", hash);
                addUser.ExecuteNonQuery();
            }
        }

        using var patientCount = connection.CreateCommand();
        patientCount.CommandText = "SELECT COUNT(*) FROM Patients";
        if (Convert.ToInt64(patientCount.ExecuteScalar()) != 0)
            return;

        using var transaction = connection.BeginTransaction();
        AddSeedPatient(connection, transaction, "John Mwangi", "Male", "2003-12-05", "+90 555 123 4567");
        AddSeedPatient(connection, transaction, "Elif Demir", "Female", "1995-08-14", "+90 555 234 5678");
        AddSeedPatient(connection, transaction, "Ali Hasan", "Male", "1988-03-22", "+90 555 345 6789");
        using (var appointments = connection.CreateCommand())
        {
            appointments.Transaction = transaction;
            appointments.CommandText = """
                INSERT INTO Appointments (PatientId, Doctor, AppointmentDate, AppointmentTime, Status) VALUES
                    (1, 'Dr. Aylin', '2026-12-17', '10:00', 'Scheduled'),
                    (2, 'Dr. Kemal', '2026-12-17', '11:30', 'Confirmed'),
                    (3, 'Dr. Aylin', '2026-12-18', '09:00', 'Pending');
                INSERT INTO MedicalRecords (PatientId, Diagnosis, Treatment, Notes, CreatedAt) VALUES
                    (1, 'Acute bronchitis', 'Antibiotics, rest, fluids', 'Follow up in 7 days.', '2026-12-17');
                """;
            appointments.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    private static void AddSeedPatient(SqliteConnection connection, SqliteTransaction transaction, string name, string gender, string dateOfBirth, string phone)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "INSERT INTO Patients (Name, Gender, DateOfBirth, Phone) VALUES ($name, $gender, $dob, $phone)";
        command.Parameters.AddWithValue("$name", name);
        command.Parameters.AddWithValue("$gender", gender);
        command.Parameters.AddWithValue("$dob", dateOfBirth);
        command.Parameters.AddWithValue("$phone", phone);
        command.ExecuteNonQuery();
    }
}
