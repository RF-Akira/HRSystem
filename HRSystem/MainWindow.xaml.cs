using HRSystem.Data;
using HRSystem.Models;
using HRSystem.Views;
using System;
using System.Windows;

namespace HRSystem
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // PENTING: Inisialisasi Database saat aplikasi pertama kali dibuka
            // Ini yang akan membuat Tabel User & Pengajuan secara otomatis jika belum ada
            DatabaseHelper.InitializeDatabase();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username dan Password wajib diisi!", "Peringatan", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Cek Login ke Database MySQL
                User? user = DatabaseHelper.ValidateLogin(username, password);

                if (user != null)
                {
                    this.Hide(); // Sembunyikan window login

                    if (user.Role == "Admin")
                    {
                        // UPDATE: Kirim object 'user' ke DashboardAdmin
                        new DashboardAdmin(user).Show();
                    }
                    else
                    {
                        // Kirim object 'user' ke DashboardPegawai
                        new DashboardPegawai(user).Show();
                    }

                    this.Close(); // Tutup window login sepenuhnya
                }
                else
                {
                    MessageBox.Show("Username atau Password salah!", "Gagal Login", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Koneksi Database Gagal. Pastikan XAMPP (MySQL) Aktif.\n\nError: {ex.Message}", "Error Database", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}