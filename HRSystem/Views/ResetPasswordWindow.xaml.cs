using MySql.Data.MySqlClient;
using System;
using System.Windows;
using BCrypt.Net; // PENTING: Library Hashing

namespace HRSystem.Views
{
    public partial class ResetPasswordWindow : Window
    {
        private int _userId;
        private const string ConnectionString = "server=localhost;user=root;password=;database=hrsystem";

        public ResetPasswordWindow(int userId)
        {
            InitializeComponent();
            _userId = userId;
        }

        private void BtnSimpan_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNewPass.Password))
            {
                MessageBox.Show("Password tidak boleh kosong!");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = "UPDATE users SET password=@p WHERE id=@id";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        // --- UPDATE HASHING: Enkripsi Password Baru ---
                        string passwordHash = BCrypt.Net.BCrypt.HashPassword(TxtNewPass.Password);
                        cmd.Parameters.AddWithValue("@p", passwordHash);
                        // ----------------------------------------------

                        cmd.Parameters.AddWithValue("@id", _userId);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Password berhasil direset!", "Sukses");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnBatal_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}