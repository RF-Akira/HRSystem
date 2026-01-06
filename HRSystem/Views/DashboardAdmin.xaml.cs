using HRSystem.Data;
using HRSystem.Models;
using MaterialDesignThemes.Wpf;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HRSystem.Views
{
    public partial class DashboardAdmin : Window
    {
        private List<Pengajuan>? listPengajuan;

        public DashboardAdmin()
        {
            InitializeComponent();
            LoadDataApproval();
        }

        private void LoadDataApproval()
        {
            // Mengambil semua tipe pengajuan (Cuti, Lembur, Kasbon, dll) dari DB
            listPengajuan = DatabaseHelper.GetDaftarPengajuan();
            dgPengajuan.ItemsSource = listPengajuan;
        }

        // --- NAVIGASI ---
        private void MenuDashboard_Click(object sender, RoutedEventArgs e)
        {
            ViewDashboard.Visibility = Visibility.Visible;
            ViewDataPegawai.Visibility = Visibility.Collapsed;
            UpdateMenuColor(BtnMenuDashboard, BtnMenuPegawai);
        }

        private void MenuPegawai_Click(object sender, RoutedEventArgs e)
        {
            ViewDashboard.Visibility = Visibility.Collapsed;
            ViewDataPegawai.Visibility = Visibility.Visible;
            UpdateMenuColor(BtnMenuPegawai, BtnMenuDashboard);
        }

        private void UpdateMenuColor(Button btnAktif, Button btnNonAktif)
        {
            btnAktif.Background = (Brush)new BrushConverter().ConvertFrom("#E3F2FD");
            var iconAktif = (PackIcon)((StackPanel)btnAktif.Content).Children[0];
            var textAktif = (TextBlock)((StackPanel)btnAktif.Content).Children[1];
            iconAktif.Foreground = (Brush)new BrushConverter().ConvertFrom("#1565C0");
            textAktif.Foreground = (Brush)new BrushConverter().ConvertFrom("#1565C0");
            textAktif.FontWeight = FontWeights.Bold;

            btnNonAktif.Background = Brushes.Transparent;
            var iconNon = (PackIcon)((StackPanel)btnNonAktif.Content).Children[0];
            var textNon = (TextBlock)((StackPanel)btnNonAktif.Content).Children[1];
            iconNon.Foreground = Brushes.Gray;
            textNon.Foreground = Brushes.Gray;
            textNon.FontWeight = FontWeights.Normal;
        }

        // --- LOGIKA APPROVAL RIIL KE DATABASE ---
        private void BtnTerima_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                UpdateStatus(id, "Disetujui");
            }
        }

        private void BtnTolak_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                UpdateStatus(id, "Ditolak");
            }
        }

        private void UpdateStatus(int id, string status)
        {
            if (listPengajuan == null) return;

            // 1. Jalankan perintah Update ke Database MySQL
            bool isSuccess = DatabaseHelper.UpdateStatusPengajuan(id, status);

            if (isSuccess)
            {
                // 2. Update status di list lokal agar UI berubah
                var item = listPengajuan.Find(x => x.Id == id);
                if (item != null) item.Status = status;

                // 3. Refresh tampilan DataGrid
                dgPengajuan.Items.Refresh();
                MessageBox.Show($"Sukses: Pengajuan ID {id} telah {status}.", "Informasi", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Gagal memperbarui status di database. Periksa koneksi MySQL Anda.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}