using HRSystem.Models;
using System.Windows;
using System.Linq; 

namespace HRSystem.Views
{
    public partial class DashboardPegawai : Window
    {
        private User? _userLogin;

        public DashboardPegawai(User user)
        {
            InitializeComponent();
            _userLogin = user;

            if (_userLogin != null)
            {
                string namaLengkap = _userLogin.FullName ?? "Pegawai";

                // 1. Update Sapaan Utama (Halo, Budi!)
                txtNamaSapaan.Text = $"Halo, {namaLengkap}!";

                // 2. Update Nama di Sidebar Bawah
                if (txtNamaBawah != null)
                    txtNamaBawah.Text = namaLengkap;

                // 3. Logika Membuat Inisial (Misal: "Budi Santoso" -> "BS")
                if (txtInisial != null)
                {
                    string inisial = "US"; // Default User
                    if (!string.IsNullOrEmpty(namaLengkap))
                    {
                        var parts = namaLengkap.Trim().Split(' ');
                        if (parts.Length >= 2)
                        {
                            // Ambil huruf pertama kata 1 dan kata 2
                            char first = parts[0].FirstOrDefault();
                            char second = parts[1].FirstOrDefault();
                            inisial = $"{first}{second}".ToUpper();
                        }
                        else if (namaLengkap.Length > 0)
                        {
                            // Ambil 1 huruf depan saja
                            inisial = namaLengkap.Substring(0, 1).ToUpper();
                        }
                    }
                    txtInisial.Text = inisial;
                }
            }
        }

        // --- NAVIGATION HANDLERS ---

        // 1. CUTI (UserControl -> Harus dibungkus Window)
        private void BukaCuti(object sender, RoutedEventArgs e)
        {
            if (_userLogin != null)
            {
                var contentCuti = new CutiView(_userLogin);
                var window = new Window
                {
                    Title = "Form Pengajuan Cuti",
                    Content = contentCuti,
                    Width = 1100,
                    Height = 750,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen,
                    ResizeMode = ResizeMode.NoResize
                };
                window.Show();
            }
        }

        // 2. LEMBUR (Window -> Langsung Show)
        private void BukaLembur(object sender, RoutedEventArgs e)
        {
            if (_userLogin != null) new LemburView(_userLogin).Show();
        }

        // 3. KASBON (Window -> Langsung Show)
        private void BukaKasbon(object sender, RoutedEventArgs e)
        {
            if (_userLogin != null) new KasbonView(_userLogin).Show();
        }

        // 4. REIMBURSEMENT (UserControl -> Harus dibungkus Window)
        private void BukaReimbursement(object sender, RoutedEventArgs e)
        {
            if (_userLogin != null)
            {
                var view = new ReimbursementView(_userLogin);
                var window = new Window
                {
                    Title = "Klaim Reimbursement",
                    Content = view,
                    Width = 1100,
                    Height = 750,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen,
                    ResizeMode = ResizeMode.NoResize
                };
                window.Show();
            }
        }

        // 5. RESIGN (Window -> Langsung Show)
        private void BukaResign(object sender, RoutedEventArgs e)
        {
            if (_userLogin != null) new ResignView(_userLogin).Show();
        }

        // 6. PROFIL SAYA (Dialog Window)
        private void BukaProfil(object sender, RoutedEventArgs e)
        {
            if (_userLogin != null)
            {
                // Gunakan ShowDialog agar fokus ke profil
                new ProfilView(_userLogin).ShowDialog();
            }
        }

        // 7. LOGOUT
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show(); // Kembali ke Login
            this.Close(); // Tutup Dashboard
        }
    }
}