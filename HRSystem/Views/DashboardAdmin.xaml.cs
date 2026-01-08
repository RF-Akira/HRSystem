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
            LoadAbsensiData();
        }

        private void LoadDataApproval()
        {
            // Mengambil semua tipe pengajuan (Cuti, Lembur, Kasbon, dll) dari DB
            listPengajuan = DatabaseHelper.GetDaftarPengajuan();
            dgPengajuan.ItemsSource = listPengajuan;
        }

        private void LoadAbsensiData()
        {
            var data = new List<AbsensiItem>
            {
                new AbsensiItem { Tanggal = "25 Okt 2023", Nama = "Budi Santoso", JamMasuk = "07:55", JamKeluar = "17:05", Status = "Hadir" },
                new AbsensiItem { Tanggal = "25 Okt 2023", Nama = "Siti Aminah", JamMasuk = "08:10", JamKeluar = "17:00", Status = "Terlambat" },
                new AbsensiItem { Tanggal = "25 Okt 2023", Nama = "Rudi Hartono", JamMasuk = "-", JamKeluar = "-", Status = "Alpa" },
                new AbsensiItem { Tanggal = "24 Okt 2023", Nama = "Budi Santoso", JamMasuk = "07:50", JamKeluar = "17:10", Status = "Hadir" },
                new AbsensiItem { Tanggal = "24 Okt 2023", Nama = "Siti Aminah", JamMasuk = "07:58", JamKeluar = "17:00", Status = "Hadir" },
            };
            dgAbsensi.ItemsSource = data;
        }

        // --- NAVIGASI ---
        private void MenuDashboard_Click(object sender, RoutedEventArgs e)
        {
            ToggleView(ViewDashboard);
            SetActiveMenu(BtnMenuDashboard, BtnMenuPegawai, BtnMenuAbsensi);
        }

        private void MenuPegawai_Click(object sender, RoutedEventArgs e)
        {
            ToggleView(ViewDataPegawai);
            SetActiveMenu(BtnMenuPegawai, BtnMenuDashboard, BtnMenuAbsensi);
        }

        private void MenuAbsensi_Click(object sender, RoutedEventArgs e)
        {
            ToggleView(ViewAbsensi);
            SetActiveMenu(BtnMenuAbsensi, BtnMenuDashboard, BtnMenuPegawai);
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }

        private void ToggleView(UIElement activeView)
        {
            if (ViewDashboard != null) ViewDashboard.Visibility = Visibility.Collapsed;
            if (ViewDataPegawai != null) ViewDataPegawai.Visibility = Visibility.Collapsed;
            if (ViewAbsensi != null) ViewAbsensi.Visibility = Visibility.Collapsed;

            activeView.Visibility = Visibility.Visible;
        }

        private void SetActiveMenu(Button active, params Button[] inactives)
        {
            // Active State
            active.Background = (Brush)new BrushConverter().ConvertFrom("#37474F")!; 
            if (active.Content is StackPanel spAktif && spAktif.Children.Count > 1)
            {
                var iconAktif = (PackIcon)spAktif.Children[0];
                var textAktif = (TextBlock)spAktif.Children[1];
                iconAktif.Foreground = (Brush)new BrushConverter().ConvertFrom("#4FC3F7")!; 
                textAktif.Foreground = Brushes.White;
                textAktif.FontWeight = FontWeights.SemiBold;
            }

            // Inactive State
            foreach(var btn in inactives)
            {
                btn.Background = Brushes.Transparent;
                if (btn.Content is StackPanel spNon && spNon.Children.Count > 1)
                {
                    var iconNon = (PackIcon)spNon.Children[0];
                    var textNon = (TextBlock)spNon.Children[1];
                    iconNon.Foreground = Brushes.Gray;
                    textNon.Foreground = Brushes.Gray;
                    textNon.FontWeight = FontWeights.Normal;
                }
            }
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

    public class AbsensiItem
    {
        public string Tanggal { get; set; } = "";
        public string Nama { get; set; } = "";
        public string JamMasuk { get; set; } = "";
        public string JamKeluar { get; set; } = "";
        public string Status { get; set; } = "";
        public string StatusColor => Status == "Hadir" ? "#10B981" : 
                                     Status == "Terlambat" ? "#F59E0B" : 
                                     Status == "Izin" ? "#3B82F6" : 
                                     Status == "Alpa" ? "#EF4444" : "#64748B";
    }
}