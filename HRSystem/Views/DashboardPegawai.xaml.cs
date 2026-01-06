using HRSystem.Models;
using System.Windows;

namespace HRSystem.Views
{
    public partial class DashboardPegawai : Window
    {
        private User? _userLogin;

        public DashboardPegawai()
        {
            InitializeComponent();
        }

        public DashboardPegawai(User user)
        {
            InitializeComponent();
            _userLogin = user;
            if (_userLogin != null)
            {
                txtNamaSapaan.Text = $"Halo, {user.FullName}!";
            }
        }

        // ==========================================
        // 1. BUKA CUTI (Tipe: UserControl)
        // ==========================================
        // Karena CutiView adalah UserControl, dia HARUS dibungkus Window baru
        private void BukaCuti(object sender, RoutedEventArgs e)
        {
            var window = new Window
            {
                Title = "Form Pengajuan Cuti",
                Content = new CutiView(), // Masukkan UserControl ke sini
                Width = 1100,
                Height = 750,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            window.Show();
        }

        // ==========================================
        // 2. BUKA LEMBUR (Tipe: Window)
        // ==========================================
        // Karena LemburView sudah berupa Window, panggil langsung .Show()
        // Jangan dibungkus 'new Window { Content = ... }' lagi!
        private void BukaLembur(object sender, RoutedEventArgs e)
        {
            var lemburWindow = new LemburView();
            lemburWindow.Show();
        }

        // ==========================================
        // 3. BUKA KASBON (Tipe: Window)
        // ==========================================
        private void BukaKasbon(object sender, RoutedEventArgs e)
        {
            var kasbonWindow = new KasbonView();
            kasbonWindow.Show();
        }

        // ==========================================
        // 4. BUKA REIMBURSEMENT (Tipe: Window)
        // ==========================================
        private void BukaReimbursement(object sender, RoutedEventArgs e)
        {
            var reimburseWindow = new ReimbursementView();
            reimburseWindow.Show();
        }

        // 5. RESIGN
        private void BukaResign(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Fitur Resign akan segera hadir.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // LOGOUT
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }
    }
}