using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace HRSystem.Views
{
    public partial class LemburView : UserControl
    {
        private List<LemburItem> _allItems = new List<LemburItem>();

        public LemburView()
        {
            InitializeComponent();
            LoadDummyData();
        }

        private void LoadDummyData()
        {
            _allItems = new List<LemburItem>
            {
                new LemburItem { Tanggal="20 Nov 2025", JamMulai="18:00", JamSelesai="22:00", TotalJam="4 Jam", Alasan="Finalisasi Project Website", Kompensasi="Rp 200.000", Status="Disetujui", StatusBgColor="Green" },
                new LemburItem { Tanggal="19 Nov 2025", JamMulai="17:00", JamSelesai="20:00", TotalJam="3 Jam", Alasan="Meeting Klien Luar Kota", Kompensasi="Rp 150.000", Status="Pending", StatusBgColor="Orange" },
                new LemburItem { Tanggal="18 Nov 2025", JamMulai="19:00", JamSelesai="23:00", TotalJam="4 Jam", Alasan="Fixing Bug Urgent", Kompensasi="Rp 200.000", Status="Disetujui", StatusBgColor="Green" },
            };
            RefreshData();
        }

        private void RefreshData()
        {
            var query = _allItems.AsEnumerable();

            if (txtSearch != null)
            {
                string search = txtSearch.Text.ToLower();
                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(x => (x.Alasan?.ToLower().Contains(search) ?? false) || 
                                             (x.Tanggal?.ToLower().Contains(search) ?? false));
                }
            }

            dgLembur.ItemsSource = query.ToList();
        }

        private void OnSearchChanged(object sender, TextChangedEventArgs e)
        {
            RefreshData();
        }

        private void BtnAjukan_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Fitur Form Pengajuan Lembur akan segera hadir!", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public class LemburItem
        {
            public string? Tanggal { get; set; }
            public string? JamMulai { get; set; }
            public string? JamSelesai { get; set; }
            public string? TotalJam { get; set; }
            public string? Alasan { get; set; }
            public string? Kompensasi { get; set; }
            public string? Status { get; set; }
            public string? StatusBgColor { get; set; }
        }
    }
}