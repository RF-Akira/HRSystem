using HRSystem.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows;

namespace HRSystem.Data
{
    public class DatabaseHelper
    {
        // Setting koneksi ke XAMPP
        private static string connectionString = "Server=localhost;Database=hrsystem;Uid=root;Pwd=;";
        private static string serverConnectionString = "Server=localhost;Uid=root;Pwd=;";

        // Fungsi ini dipanggil saat Start: Membuat Tabel jika belum ada
        public static void InitializeDatabase()
        {
            try
            {
                // 0. BUAT DATABASE JIKA BELUM ADA
                using (var serverConn = new MySqlConnection(serverConnectionString))
                {
                    serverConn.Open();
                    string sqlDb = "CREATE DATABASE IF NOT EXISTS hrsystem";
                    using (var cmd = new MySqlCommand(sqlDb, serverConn)) { cmd.ExecuteNonQuery(); }
                }

                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    // 1. BUAT TABEL USERS (Login)
                    string sqlUser = @"
                        CREATE TABLE IF NOT EXISTS Users (
                            Id INT AUTO_INCREMENT PRIMARY KEY,
                            Username VARCHAR(50) UNIQUE,
                            Password VARCHAR(255),
                            FullName VARCHAR(100),
                            Role VARCHAR(20)
                        )";
                    using (var cmd = new MySqlCommand(sqlUser, connection)) { cmd.ExecuteNonQuery(); }

                    // 2. BUAT TABEL PENGAJUAN (Cuti, Izin, Lembur, dll)
                    string sqlPengajuan = @"
                        CREATE TABLE IF NOT EXISTS Pengajuan (
                            Id INT AUTO_INCREMENT PRIMARY KEY,
                            UserId INT,
                            NamaPegawai VARCHAR(100),
                            Tipe VARCHAR(50),      
                            Keterangan TEXT,
                            Tanggal VARCHAR(50),
                            Status VARCHAR(20)     
                        )";
                    using (var cmd = new MySqlCommand(sqlPengajuan, connection)) { cmd.ExecuteNonQuery(); }

                    // 3. ISI DATA DEFAULT (Hanya jika kosong)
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
                MessageBox.Show("Error Init DB: " + ex.Message + "\nPastikan XAMPP (MySQL) sudah Aktif!", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Fungsi Login: Cek ke Database Asli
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
            catch (Exception ex)
            {
                MessageBox.Show("Koneksi Database Gagal: " + ex.Message + "\nPastikan XAMPP nyala!", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }
            return null;
        }

        // ==========================================
        // FITUR BARU: UPDATE STATUS (APPROVAL)
        // ==========================================
        public static bool UpdateStatusPengajuan(int id, string statusBaru)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    // Menjalankan perintah UPDATE ke MySQL
                    string query = "UPDATE Pengajuan SET Status=@status WHERE Id=@id";
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@status", statusBaru);
                        cmd.Parameters.AddWithValue("@id", id);
                        return cmd.ExecuteNonQuery() > 0; // Mengembalikan true jika ada baris yang berubah
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Update Error: " + ex.Message);
                return false;
            }
        }

        // ==========================================
        // FITUR BARU: TAMBAH PENGAJUAN (INSERT)
        // ==========================================
        public static bool AddPengajuan(int userId, string nama, string tipe, string ket, string tgl)
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Pengajuan (UserId, NamaPegawai, Tipe, Keterangan, Tanggal, Status) " +
                                 "VALUES (@uid, @nama, @tipe, @ket, @tgl, 'Pending')";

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

        // Fungsi Ambil Data Pengajuan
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
                                list.Add(new Pengajuan
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    NamaPegawai = reader["NamaPegawai"]?.ToString(),
                                    Tipe = reader["Tipe"]?.ToString(),
                                    Keterangan = reader["Keterangan"]?.ToString(),
                                    Tanggal = reader["Tanggal"]?.ToString(),
                                    Status = reader["Status"]?.ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch { }
            return list;
        }
    }
}