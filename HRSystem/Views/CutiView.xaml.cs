using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

// PENTING: Namespace harus HRSystem.Views agar DashboardPegawai bisa membacanya
namespace HRSystem.Views
{
    public partial class CutiView : UserControl
    {
        private List<CutiItem> _allItems = new List<CutiItem>();
        private string _currentFilter = "Semua";

        public CutiView()
        {
            InitializeComponent();
            LoadDummyData();
        }

        private void LoadDummyData()
        {
            _allItems = new List<CutiItem>
            {
                new CutiItem { Jenis = "Cuti Tahunan", TglMulai = "15 Nov 2025", TglSelesai = "20 Nov 2025", Durasi = "6 hari", Alasan = "Liburan keluarga", Status = "Pending", WarnaStatus = "#AB47BC" },
                new CutiItem { Jenis = "Sakit", TglMulai = "18 Nov 2025", TglSelesai = "18 Nov 2025", Durasi = "1 hari", Alasan = "Demam tinggi", Status = "Disetujui", WarnaStatus = "#FF1744" },
                new CutiItem { Jenis = "Izin", TglMulai = "19 Nov 2025", TglSelesai = "19 Nov 2025", Durasi = "1 hari", Alasan = "Acara keluarga", Status = "Pending", WarnaStatus = "#AB47BC" },
                new CutiItem { Jenis = "Cuti Tahunan", TglMulai = "22 Nov 2025", TglSelesai = "25 Nov 2025", Durasi = "4 hari", Alasan = "Mudik", Status = "Ditolak", WarnaStatus = "#D32F2F" },
                new CutiItem { Jenis = "Sakit", TglMulai = "10 Nov 2025", TglSelesai = "11 Nov 2025", Durasi = "2 hari", Alasan = "Flu", Status = "Disetujui", WarnaStatus = "#FF1744" },
            };

            RefreshData();
        }

        private void RefreshData()
        {
            // Safety check: if controls aren't initialized yet, skip refreshing
            if (DaftarCutiGrid == null) return;

            var query = _allItems.AsEnumerable();

            // Filter by Category
            if (_currentFilter != "Semua")
            {
                query = query.Where(x => x.Jenis == _currentFilter);
            }

            // Filter by Search Text
            if (txtSearch != null)
            {
                string search = txtSearch.Text.ToLower();
                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(x => (x.Alasan?.ToLower().Contains(search) ?? false) || 
                                             (x.Jenis?.ToLower().Contains(search) ?? false));
                }
            }

            DaftarCutiGrid.ItemsSource = query.ToList();
        }

        private void OnFilterChanged(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && rb.IsChecked == true)
            {
                _currentFilter = rb.Tag?.ToString() ?? "Semua";
                RefreshData();
            }
        }

        private void OnSearchChanged(object sender, TextChangedEventArgs e)
        {
            RefreshData();
        }

        private void BtnAjukan_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Fitur Form Pengajuan Cuti akan segera hadir!", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    public class CutiItem
    {
        public string? Jenis { get; set; }
        public string? TglMulai { get; set; }
        public string? TglSelesai { get; set; }
        public string? Durasi { get; set; }
        public string? Alasan { get; set; }
        public string? Status { get; set; }
        public string? WarnaStatus { get; set; }
    }
}