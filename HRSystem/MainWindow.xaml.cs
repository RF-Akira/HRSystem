using HRSystem.Models;
using HRSystem.Views;
using MySql.Data.MySqlClient;
using System;
using System.Windows;
using BCrypt.Net; // PENTING: Pastikan Library ini sudah diinstall

namespace HRSystem
{
    public partial class MainWindow : Window
    {
        // Konfigurasi Database
        private const string ConnectionString = "server=localhost;user=root;password=;database=hrsystem";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Password;

            // 1. Validasi Input
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username dan Password wajib diisi!", "Peringatan", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();

                    // 2. Cek User di Database (Hanya cari Username, Password dicek nanti)
                    string query = "SELECT id, full_name, username, password, role FROM users WHERE username=@u";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);

                        // Parameter password dihapus karena tidak dicek di SQL lagi

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) // Jika Username Ditemukan
                            {
                                // Ambil data dari database
                                string dbPass = reader.GetString("password"); // Password di DB (bisa Hash, bisa Plain)
                                string role = reader.GetString("role");
                                int id = reader.GetInt32("id");
                                string fullName = reader.GetString("full_name");

                                // 3. VERIFIKASI PASSWORD (Hybrid: Hash & Plain Text)
                                bool isPasswordValid = false;

                                // Cek apakah password di DB adalah Hash (biasanya diawali $2a$, $2b$, $2y$)
                                if (dbPass.StartsWith("$2a$") || dbPass.StartsWith("$2b$") || dbPass.StartsWith("$2y$"))
                                {
                                    // Verifikasi Hashing (Aman)
                                    isPasswordValid = BCrypt.Net.BCrypt.Verify(password, dbPass);
                                }
                                else
                                {
                                    // Verifikasi Biasa (Untuk akun lama "123" biar tidak error)
                                    isPasswordValid = (password == dbPass);
                                }

                                if (isPasswordValid)
                                {
                                    // --- LOGIN SUKSES ---

                                    // Buat object User
                                    User loggedInUser = new User
                                    {
                                        Id = id,
                                        FullName = fullName,
                                        Username = username,
                                        Role = role
                                    };

                                    this.Hide();

                                    // Arahkan ke Dashboard sesuai Role
                                    if (loggedInUser.Role == "Admin")
                                    {
                                        new DashboardAdmin(loggedInUser).Show();
                                    }
                                    else
                                    {
                                        new DashboardPegawai(loggedInUser).Show();
                                    }

                                    this.Close();
                                }
                                else
                                {
                                    // Password Salah
                                    MessageBox.Show("Username atau Password salah!", "Gagal Login", MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                            }
                            else
                            {
                                // Username Tidak Ditemukan
                                MessageBox.Show("Username atau Password salah!", "Gagal Login", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Tidak dapat terhubung ke Database!\nPastikan XAMPP Aktif.\n\nError: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Terjadi kesalahan: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}