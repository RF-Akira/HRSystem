using HRSystem.Data;
using HRSystem.Models;
using MaterialDesignThemes.Wpf;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HRSystem.Views
{
    public partial class DashboardAdmin : Window
    {
        private List<Pengajuan> listPengajuan = new List<Pengajuan>();
        private User? _currentUser;

        public DashboardAdmin(User user)
        {
            InitializeComponent();
            _currentUser = user;
            if (_currentUser != null)
            {
                TxtNamaAdmin.Text = $"Halo, {_currentUser.FullName ?? "Admin"}";
            }
            RefreshData();

            // Set Default Active Menu
            SetMenuColorActive(BtnMenuDashboard);
        }

        public DashboardAdmin()
        {
            InitializeComponent();
            RefreshData();
        }

        private void RefreshData()
        {
            // 1. Ambil Data Pengajuan Lengkap
            var dataFull = DatabaseHelper.GetDaftarPengajuan();
            listPengajuan = dataFull ?? new List<Pengajuan>();
            dgPengajuan.ItemsSource = listPengajuan;

            // 2. Ambil Aktivitas Terbaru (Real-time dari DB)
            var recentActivity = DatabaseHelper.GetRecentActivity();
            dgAktivitas.ItemsSource = recentActivity;

            // 3. Update Statistik Card
            if (TxtTotalPegawai != null)
                TxtTotalPegawai.Text = DatabaseHelper.GetTotalPegawai().ToString();

            if (TxtPending != null)
                TxtPending.Text = listPengajuan.FindAll(x => x.Status == "Pending").Count.ToString();

            // Placeholder Absensi
            if (TxtHadir != null)
                TxtHadir.Text = "0";
        }

        // --- NAVIGASI MENU ---
        private void MenuDashboard_Click(object sender, RoutedEventArgs e)
        {
            ShowView(ViewDashboard, "Dashboard Overview", BtnMenuDashboard);
            RefreshData();
        }

        private void MenuApproval_Click(object sender, RoutedEventArgs e)
        {
            ShowView(ViewDataPegawai, "Daftar Persetujuan", BtnMenuApproval);
        }

        private void MenuBuatAkun_Click(object sender, RoutedEventArgs e)
        {
            ShowView(ViewBuatAkun, "Rekrutmen Pegawai", BtnMenuBuatAkun);
        }

        private void ShowView(UIElement viewToShow, string title, Button activeBtn)
        {
            ViewDashboard.Visibility = Visibility.Collapsed;
            ViewDataPegawai.Visibility = Visibility.Collapsed;
            ViewBuatAkun.Visibility = Visibility.Collapsed;

            viewToShow.Visibility = Visibility.Visible;
            TxtJudulHalaman.Text = title;

            // Reset Warna
            ResetMenuColor(BtnMenuDashboard);
            ResetMenuColor(BtnMenuApproval);
            ResetMenuColor(BtnMenuBuatAkun);

            SetMenuColorActive(activeBtn);
        }

        // --- FIX CS8600: PERBAIKAN WARNA ---
        private void SetMenuColorActive(Button btn)
        {
            var converter = new BrushConverter();

            // Mengubah Hex ke Brush dengan aman
            var bgBrush = (Brush?)converter.ConvertFrom("#E3F2FD");
            btn.Background = bgBrush ?? Brushes.LightBlue;

            if (btn.Content is StackPanel sp)
            {
                var fgBrush = (Brush?)converter.ConvertFrom("#1565C0");
                var finalBrush = fgBrush ?? Brushes.DarkBlue;

                if (sp.Children.Count > 0 && sp.Children[0] is PackIcon icon)
                {
                    icon.Foreground = finalBrush;
                }

                if (sp.Children.Count > 1 && sp.Children[1] is TextBlock txt)
                {
                    txt.Foreground = finalBrush;
                    txt.FontWeight = FontWeights.Bold;
                }
            }
        }

        private void ResetMenuColor(Button btn)
        {
            btn.Background = Brushes.Transparent;
            if (btn.Content is StackPanel sp)
            {
                // Reset Icon
                if (sp.Children.Count > 0 && sp.Children[0] is PackIcon icon)
                {
                    // Khusus Dashboard Icon defaultnya biru, yang lain gray
                    if (btn.Name == "BtnMenuDashboard")
                        icon.Foreground = (Brush?)new BrushConverter().ConvertFrom("#1565C0") ?? Brushes.Blue;
                    else
                        icon.Foreground = Brushes.Gray;
                }

                // Reset Text
                if (sp.Children.Count > 1 && sp.Children[1] is TextBlock txt)
                {
                    txt.Foreground = Brushes.Gray;
                    txt.FontWeight = FontWeights.Normal;
                }
            }
        }

        // --- BUAT AKUN ---
        private void BtnSimpanUser_Click(object sender, RoutedEventArgs e)
        {
            string nama = TxtRegNama.Text;
            string user = TxtRegUser.Text;
            string pass = TxtRegPass.Password;
            string role = (CmbRegRole.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Pegawai";

            if (string.IsNullOrWhiteSpace(nama) || string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Semua data wajib diisi!", "Peringatan");
                return;
            }

            if (DatabaseHelper.AddUser(user, pass, nama, role))
            {
                MessageBox.Show("User berhasil dibuat!", "Sukses");
                TxtRegNama.Clear(); TxtRegUser.Clear(); TxtRegPass.Clear();
                RefreshData();
            }
            else
            {
                MessageBox.Show("Gagal. Username mungkin sudah ada.", "Error");
            }
        }

        // --- APPROVAL ---
        private void BtnTerima_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id) UpdateStatus(id, "Disetujui");
        }

        private void BtnTolak_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id) UpdateStatus(id, "Ditolak");
        }

        private void UpdateStatus(int id, string status)
        {
            if (DatabaseHelper.UpdateStatusPengajuan(id, status))
            {
                RefreshData();
                MessageBox.Show($"Status diubah menjadi {status}.");
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Logout dari sistem?", "Konfirmasi", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                new MainWindow().Show();
                this.Close();
            }
        }
    }
}