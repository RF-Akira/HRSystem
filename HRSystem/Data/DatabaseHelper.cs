using HRSystem.Models;
using MySql.Data.MySqlClient;

namespace HRSystem.Data
{
    public class DatabaseHelper
    {
        // Ensure this connection string matches your XAMPP settings
        private static string connectionString = "Server=localhost;Database=hrsystem;Uid=root;Pwd=;";

        public static void InitializeDatabase()
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string sqlUser = @"CREATE TABLE IF NOT EXISTS Users (
                            Id INT AUTO_INCREMENT PRIMARY KEY,
                            Username VARCHAR(50) UNIQUE,
                            Password VARCHAR(255),
                            FullName VARCHAR(100),
                            Role VARCHAR(20)
                        )";
                    using (var cmd = new MySqlCommand(sqlUser, connection)) { cmd.ExecuteNonQuery(); }

                    string sqlPengajuan = @"CREATE TABLE IF NOT EXISTS Pengajuan (
                            Id INT AUTO_INCREMENT PRIMARY KEY,
                            UserId INT,
                            NamaPegawai VARCHAR(100),
                            Tipe VARCHAR(50),
                            Keterangan TEXT,
                            Tanggal VARCHAR(50),
                            Status VARCHAR(20)
                        )";
                    using (var cmd = new MySqlCommand(sqlPengajuan, connection)) { cmd.ExecuteNonQuery(); }

                    // Default Data
                    string cekData = "SELECT COUNT(*) FROM Users";
                    using (var cmdCheck = new MySqlCommand(cekData, connection))
                    {
                        long count = Convert.ToInt64(cmdCheck.ExecuteScalar());
                        if (count == 0)
                        {
                            string sqlInsert = "INSERT INTO Users (Username, Password, FullName, Role) VALUES " +
                                               "('admin', 'admin123', 'Super Admin', 'Admin')," +
                                               "('budi', '123', 'Budi Santoso', 'Pegawai')";
                            using (var cmdInsert = new MySqlCommand(sqlInsert, connection)) { cmdInsert.ExecuteNonQuery(); }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error Init DB: " + ex.Message);
            }
        }

        // --- AUTHENTICATION ---
        public static User? ValidateLogin(string username, string password)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Users WHERE Username=@u AND Password=@p";
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@u", username);
                        command.Parameters.AddWithValue("@p", password);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Username = reader["Username"].ToString(),
                                    FullName = reader["FullName"].ToString(),
                                    Role = reader["Role"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch { return null; }
            return null;
        }

        // --- USER MANAGEMENT ---
        public static bool AddUser(string username, string password, string fullname, string role)
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string check = "SELECT COUNT(*) FROM Users WHERE Username=@u";
                    using (var cmdCheck = new MySqlCommand(check, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@u", username);
                        long exist = Convert.ToInt64(cmdCheck.ExecuteScalar());
                        if (exist > 0) return false;
                    }

                    string sql = "INSERT INTO Users (Username, Password, FullName, Role) VALUES (@u, @p, @fn, @r)";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@p", password);
                        cmd.Parameters.AddWithValue("@fn", fullname);
                        cmd.Parameters.AddWithValue("@r", role);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        public static List<User> GetAllUsers()
        {
            List<User> list = new List<User>();
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Users ORDER BY FullName ASC";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new User
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Username = reader["Username"].ToString(),
                                    Password = reader["Password"].ToString(),
                                    FullName = reader["FullName"].ToString(),
                                    Role = reader["Role"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch { }
            return list;
        }

        public static bool DeleteUser(int id)
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Users WHERE Id=@id";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        // --- PENGAJUAN ---
        public static bool AddPengajuan(int userId, string nama, string tipe, string ket, string tgl)
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Pengajuan (UserId, NamaPegawai, Tipe, Keterangan, Tanggal, Status) VALUES (@uid, @nama, @tipe, @ket, @tgl, 'Pending')";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", userId);
                        cmd.Parameters.AddWithValue("@nama", nama);
                        cmd.Parameters.AddWithValue("@tipe", tipe);
                        cmd.Parameters.AddWithValue("@ket", ket);
                        cmd.Parameters.AddWithValue("@tgl", tgl);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        public static bool UpdateStatusPengajuan(int id, string statusBaru)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "UPDATE Pengajuan SET Status=@status WHERE Id=@id";
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@status", statusBaru);
                        cmd.Parameters.AddWithValue("@id", id);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        public static bool DeletePengajuan(int id)
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Pengajuan WHERE Id=@id";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        public static List<Pengajuan> GetDaftarPengajuan()
        {
            List<Pengajuan> list = new List<Pengajuan>();
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Pengajuan ORDER BY Id DESC";
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(MapReaderToPengajuan(reader));
                            }
                        }
                    }
                }
            }
            catch { }
            return list;
        }

        public static List<Pengajuan> GetPengajuanByUser(int userId)
        {
            List<Pengajuan> list = new List<Pengajuan>();
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Pengajuan WHERE UserId=@uid ORDER BY Id DESC";
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@uid", userId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(MapReaderToPengajuan(reader));
                            }
                        }
                    }
                }
            }
            catch { }
            return list;
        }

        public static List<Pengajuan> GetRecentActivity()
        {
            List<Pengajuan> list = new List<Pengajuan>();
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Pengajuan ORDER BY Id DESC LIMIT 5";
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(MapReaderToPengajuan(reader));
                            }
                        }
                    }
                }
            }
            catch { }
            return list;
        }

        public static int GetTotalPegawai()
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM Users WHERE Role='Pegawai'";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch { return 0; }
        }

        // --- ATTENDANCE / ABSENSI (NEW) ---

        // 1. Create Table & Insert Dummy Data
        public static void CreateAbsensiTable()
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"CREATE TABLE IF NOT EXISTS Absensi (
                        Id INT AUTO_INCREMENT PRIMARY KEY,
                        UserId INT,
                        NamaPegawai VARCHAR(100),
                        Tanggal VARCHAR(20),
                        WaktuMasuk VARCHAR(20),
                        WaktuKeluar VARCHAR(20),
                        Status VARCHAR(50)
                    )";
                    using (var cmd = new MySqlCommand(sql, conn)) { cmd.ExecuteNonQuery(); }

                    // Insert Dummy Data if Empty
                    string check = "SELECT COUNT(*) FROM Absensi";
                    using (var cmdCheck = new MySqlCommand(check, conn))
                    {
                        if (Convert.ToInt64(cmdCheck.ExecuteScalar()) == 0)
                        {
                            string dummy = "INSERT INTO Absensi (UserId, NamaPegawai, Tanggal, WaktuMasuk, WaktuKeluar, Status) VALUES " +
                                "('2', 'Budi Santoso', '06 Jan 2026', '07:55', '17:05', 'Tepat Waktu')," +
                                "('2', 'Budi Santoso', '05 Jan 2026', '08:15', '17:00', 'Terlambat')," +
                                "('2', 'Budi Santoso', '04 Jan 2026', '07:50', '17:10', 'Tepat Waktu')";
                            using (var cmdIn = new MySqlCommand(dummy, conn)) { cmdIn.ExecuteNonQuery(); }
                        }
                    }
                }
            }
            catch { }
        }

        // 2. Get Attendance Report
        public static List<AbsensiRecord> GetLaporanAbsensi()
        {
            List<AbsensiRecord> list = new List<AbsensiRecord>();
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Absensi ORDER BY Id DESC";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new AbsensiRecord
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    NamaPegawai = reader["NamaPegawai"].ToString(),
                                    Tanggal = reader["Tanggal"].ToString(),
                                    WaktuMasuk = reader["WaktuMasuk"].ToString(),
                                    WaktuKeluar = reader["WaktuKeluar"].ToString(),
                                    Status = reader["Status"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch { }
            return list;
        }

        private static Pengajuan MapReaderToPengajuan(MySqlDataReader reader)
        {
            return new Pengajuan
            {
                Id = Convert.ToInt32(reader["Id"]),
                NamaPegawai = reader["NamaPegawai"]?.ToString(),
                Tipe = reader["Tipe"]?.ToString(),
                Keterangan = reader["Keterangan"]?.ToString(),
                Tanggal = reader["Tanggal"]?.ToString(),
                Status = reader["Status"]?.ToString()
            };
        }
    }

    // --- MODEL FOR ATTENDANCE ---
    public class AbsensiRecord
    {
        public int Id { get; set; }
        public string? NamaPegawai { get; set; }
        public string? Tanggal { get; set; }
        public string? WaktuMasuk { get; set; }
        public string? WaktuKeluar { get; set; }
        public string? Status { get; set; } // Tepat Waktu / Terlambat

        public string StatusColor => Status == "Terlambat" ? "Red" : "Green";
    }
}