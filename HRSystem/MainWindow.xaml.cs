using HRSystem.Data;
using HRSystem.Models;
using HRSystem.Views;
using System.Windows;

namespace HRSystem
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // PENTING: Inisialisasi Database saat aplikasi pertama kali dibuka
            // Ini yang akan membuat Tabel User & Pengajuan secara otomatis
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
                // MODE NYATA: Cek ke Database MySQL
                User? user = DatabaseHelper.ValidateLogin(username, password);

                if (user != null)
                {
                    this.Hide();

                    if (user.Role == "Admin")
                    {
                        new DashboardAdmin().Show();
                    }
                    else
                    {
                        new DashboardPegawai(user).Show();
                    }

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Username atau Password salah!", "Gagal Login", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Koneksi Database Gagal. Pastikan XAMPP Aktif.\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}