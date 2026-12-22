using System.Data;
using System.Security.Cryptography;
using Microsoft.Data.Sqlite;

namespace hospital_mangement_project;

internal static partial class HospitalDatabase
{
    // Creates the new module tables and upgrades databases created by earlier versions.
    private static void MigrateAndExtend(SqliteConnection connection)
    {
        AddColumnIfMissing(connection, "Users", "Role", "TEXT NOT NULL DEFAULT 'Admin'");
        AddColumnIfMissing(connection, "Users", "PatientId", "INTEGER REFERENCES Patients(Id)");
        AddColumnIfMissing(connection, "Patients", "BloodGroup", "TEXT NOT NULL DEFAULT ''");
        AddColumnIfMissing(connection, "Patients", "Address", "TEXT NOT NULL DEFAULT ''");

        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Doctors (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL UNIQUE,
                Specialty TEXT NOT NULL,
                Phone TEXT NOT NULL,
                Email TEXT NOT NULL,
                Status TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Staff (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Role TEXT NOT NULL,
                Department TEXT NOT NULL,
                Phone TEXT NOT NULL,
                Shift TEXT NOT NULL,
                Status TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Invoices (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                PatientId INTEGER NOT NULL REFERENCES Patients(Id),
                Description TEXT NOT NULL,
                Amount REAL NOT NULL,
                Status TEXT NOT NULL,
                InvoiceDate TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Medicines (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Category TEXT NOT NULL,
                Stock INTEGER NOT NULL,
                UnitPrice REAL NOT NULL,
                ExpiryDate TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Rooms (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                RoomNumber TEXT NOT NULL UNIQUE,
                RoomType TEXT NOT NULL,
                Beds INTEGER NOT NULL,
                Occupied INTEGER NOT NULL,
                Status TEXT NOT NULL
            );
            """;
        command.ExecuteNonQuery();
    }

    private static void AddColumnIfMissing(SqliteConnection connection, string table, string column, string definition)
    {
        using var check = connection.CreateCommand();
        check.CommandText = $"SELECT COUNT(*) FROM pragma_table_info('{table}') WHERE name = '{column}'";
        if (Convert.ToInt64(check.ExecuteScalar()) > 0)
            return;
        using var alter = connection.CreateCommand();
        alter.CommandText = $"ALTER TABLE {table} ADD COLUMN {column} {definition}";
        alter.ExecuteNonQuery();
    }

    private static void SeedExtendedData(SqliteConnection connection)
    {
        // Demo users for the other roles (the admin user is created by SeedDemoData).
        AddSeedUser(connection, "doctor", "doctor123", "Doctor");
        AddSeedUser(connection, "staff", "staff123", "Staff");
        using (var firstPatient = connection.CreateCommand())
        {
            firstPatient.CommandText = "SELECT MIN(Id) FROM Patients";
            if (firstPatient.ExecuteScalar() is long patientId)
                AddSeedUser(connection, "patient", "patient123", "Patient", patientId);
        }
        using (var firstPatient = connection.CreateCommand())
        {
            firstPatient.CommandText = "SELECT MIN(Id) FROM Patients";
            if (firstPatient.ExecuteScalar() is long patientId)
                AddSeedUser(connection, "patient", "patient123", "Patient", patientId);
        }

        if (Count(connection, "Doctors") == 0)
            Run(connection, """
                INSERT INTO Doctors (Name, Specialty, Phone, Email, Status) VALUES
                    ('Dr. Aylin', 'General Medicine', '+90 555 111 0001', 'aylin@hospital.local', 'Available'),
                    ('Dr. Kemal', 'Cardiology', '+90 555 111 0002', 'kemal@hospital.local', 'Available'),
                    ('Dr. Selin', 'Pediatrics', '+90 555 111 0003', 'selin@hospital.local', 'On leave');
                """);
        if (Count(connection, "Staff") == 0)
            Run(connection, """
                INSERT INTO Staff (Name, Role, Department, Phone, Shift, Status) VALUES
                    ('Mehmet Yilmaz', 'Nurse', 'Emergency', '+90 555 222 0001', 'Morning', 'Active'),
                    ('Zeynep Kaya', 'Receptionist', 'Front desk', '+90 555 222 0002', 'Morning', 'Active'),
                    ('Can Ozturk', 'Pharmacist', 'Pharmacy', '+90 555 222 0003', 'Evening', 'Active'),
                    ('Derya Aksoy', 'Lab technician', 'Laboratory', '+90 555 222 0004', 'Night', 'Active');
                """);
        if (Count(connection, "Invoices") == 0)
            Run(connection, """
                INSERT INTO Invoices (PatientId, Description, Amount, Status, InvoiceDate) VALUES
                    (1, 'Consultation and chest X-ray', 1250.00, 'Paid', '2026-12-17'),
                    (2, 'Cardiology consultation', 900.00, 'Unpaid', '2026-12-17'),
                    (3, 'General check-up', 600.00, 'Partial', '2026-12-18');
                """);
        if (Count(connection, "Medicines") == 0)
            Run(connection, """
                INSERT INTO Medicines (Name, Category, Stock, UnitPrice, ExpiryDate) VALUES
                    ('Amoxicillin 500mg', 'Antibiotic', 120, 4.50, '2027-08-01'),
                    ('Paracetamol 500mg', 'Painkiller', 340, 1.20, '2028-01-15'),
                    ('Ibuprofen 400mg', 'Painkiller', 8, 2.10, '2027-03-30'),
                    ('Salbutamol inhaler', 'Respiratory', 25, 12.00, '2026-12-31');
                """);
        if (Count(connection, "Rooms") == 0)
            Run(connection, """
                INSERT INTO Rooms (RoomNumber, RoomType, Beds, Occupied, Status) VALUES
                    ('101', 'General ward', 6, 4, 'Available'),
                    ('102', 'General ward', 6, 6, 'Full'),
                    ('201', 'ICU', 4, 2, 'Available'),
                    ('301', 'Private', 1, 0, 'Available'),
                    ('ER-1', 'Emergency', 8, 3, 'Available');
                """);
    }

    private static void AddSeedUser(SqliteConnection connection, string username, string password, string role, long? patientId = null)
    {
        using var exists = connection.CreateCommand();
        exists.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = $u COLLATE NOCASE";
        exists.Parameters.AddWithValue("$u", username);
        if (Convert.ToInt64(exists.ExecuteScalar()) > 0)
            return;
        InsertUser(connection, username, password, role, patientId);
    }

    private static void InsertUser(SqliteConnection connection, string username, string password, string role, long? patientId = null)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 120_000, HashAlgorithmName.SHA256, 32);
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Users (Username, PasswordSalt, PasswordHash, Role, PatientId) VALUES ($u, $s, $h, $r, $p)";
        command.Parameters.AddWithValue("$p", patientId is null ? DBNull.Value : patientId.Value);
        command.Parameters.AddWithValue("$u", username.Trim());
        command.Parameters.AddWithValue("$s", salt);
        command.Parameters.AddWithValue("$h", hash);
        command.Parameters.AddWithValue("$r", role);
        command.ExecuteNonQuery();
    }

    private static long Count(SqliteConnection connection, string table)
    {
        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT COUNT(*) FROM {table}";
        return Convert.ToInt64(command.ExecuteScalar());
    }

    private static void Run(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    public static string GetRole(string username)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Role FROM Users WHERE Username = $u COLLATE NOCASE";
        command.Parameters.AddWithValue("$u", username.Trim());
        return command.ExecuteScalar() as string ?? "Staff";
    }

    public static long? GetPatientId(string username)
    {
        var table = Query("SELECT PatientId FROM Users WHERE Username = $u COLLATE NOCASE", ("$u", username.Trim()));
        return table.Rows.Count > 0 && table.Rows[0][0] is not DBNull ? Convert.ToInt64(table.Rows[0][0]) : null;
    }

    // ---- patient portal: every statement is scoped to the logged-in patient's own id ----

    public static void BookAppointment(long patientId, string doctor, string date, string time)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Appointments (PatientId, Doctor, AppointmentDate, AppointmentTime, Status) VALUES ($p, $d, $date, $time, 'Pending')";
        command.Parameters.AddWithValue("$p", patientId);
        command.Parameters.AddWithValue("$d", doctor);
        command.Parameters.AddWithValue("$date", date);
        command.Parameters.AddWithValue("$time", time);
        command.ExecuteNonQuery();
    }

    public static bool CancelAppointment(long patientId, long appointmentId)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Appointments SET Status = 'Cancelled' WHERE Id = $id AND PatientId = $p AND Status IN ('Pending', 'Scheduled', 'Confirmed')";
        command.Parameters.AddWithValue("$id", appointmentId);
        command.Parameters.AddWithValue("$p", patientId);
        return command.ExecuteNonQuery() > 0;
    }

    public static void UpdateContact(long patientId, string phone, string address)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Patients SET Phone = $phone, Address = $address WHERE Id = $p";
        command.Parameters.AddWithValue("$phone", phone);
        command.Parameters.AddWithValue("$address", address);
        command.Parameters.AddWithValue("$p", patientId);
        command.ExecuteNonQuery();
    }

    // ---- generic module access (table/column names come only from EntityDefinition, never from user input) ----

    public static DataTable Query(string sql, params (string Name, object? Value)[] parameters)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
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

    public static double Scalar(string sql)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        var value = command.ExecuteScalar();
        return value is null or DBNull ? 0 : Convert.ToDouble(value);
    }

    public static DataRow? GetRow(EntityDefinition entity, long id)
    {
        var table = Query($"SELECT * FROM {entity.Table} WHERE Id = $id", ("$id", id));
        return table.Rows.Count == 0 ? null : table.Rows[0];
    }

    public static void Save(EntityDefinition entity, long? id, IReadOnlyDictionary<string, object?> values)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        if (entity.Table == "Users")
        {
            SaveUser(connection, id, values);
            return;
        }

        var fields = entity.Fields.Where(f => f.Kind != FieldKind.Password).ToList();
        using var command = connection.CreateCommand();
        if (id is null)
            command.CommandText = $"INSERT INTO {entity.Table} ({string.Join(", ", fields.Select(f => f.Column))}) VALUES ({string.Join(", ", fields.Select(f => "$" + f.Column))})";
        else
        {
            command.CommandText = $"UPDATE {entity.Table} SET {string.Join(", ", fields.Select(f => $"{f.Column} = ${f.Column}"))} WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id.Value);
        }
        foreach (var field in fields)
            command.Parameters.AddWithValue("$" + field.Column, values[field.Column] ?? DBNull.Value);
        command.ExecuteNonQuery();
    }

    private static void SaveUser(SqliteConnection connection, long? id, IReadOnlyDictionary<string, object?> values)
    {
        var username = Convert.ToString(values["Username"])!.Trim();
        var role = Convert.ToString(values["Role"])!;
        var password = Convert.ToString(values["Password"]) ?? "";
        long? patientId = role == "Patient" && values["PatientId"] is { } linked && linked is not DBNull ? Convert.ToInt64(linked) : null;
        if (id is null)
        {
            InsertUser(connection, username, password, role, patientId);
            return;
        }

        using var command = connection.CreateCommand();
        if (password.Length == 0)
            command.CommandText = "UPDATE Users SET Username = $u, Role = $r, PatientId = $p WHERE Id = $id";
        else
        {
            var salt = RandomNumberGenerator.GetBytes(16);
            command.CommandText = "UPDATE Users SET Username = $u, Role = $r, PatientId = $p, PasswordSalt = $s, PasswordHash = $h WHERE Id = $id";
            command.Parameters.AddWithValue("$s", salt);
            command.Parameters.AddWithValue("$h", Rfc2898DeriveBytes.Pbkdf2(password, salt, 120_000, HashAlgorithmName.SHA256, 32));
        }
        command.Parameters.AddWithValue("$u", username);
        command.Parameters.AddWithValue("$r", role);
        command.Parameters.AddWithValue("$p", patientId is null ? DBNull.Value : patientId.Value);
        command.Parameters.AddWithValue("$id", id.Value);
        command.ExecuteNonQuery();
    }

    public static void Delete(EntityDefinition entity, long id)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        if (entity.Table == "Users")
        {
            using var admins = connection.CreateCommand();
            admins.CommandText = "SELECT COUNT(*) FROM Users WHERE Role = 'Admin' AND Id <> $id";
            admins.Parameters.AddWithValue("$id", id);
            if (Convert.ToInt64(admins.ExecuteScalar()) == 0)
                throw new InvalidOperationException("At least one administrator account must remain.");
        }
        using var command = connection.CreateCommand();
        command.CommandText = $"DELETE FROM {entity.Table} WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
}
