using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace HRSystem.Views
{
    public partial class KasbonView : UserControl
    {
        private List<KasbonItem> _allItems = new List<KasbonItem>();

        public KasbonView()
        {
            InitializeComponent();
            LoadDummyData();
        }

        private void LoadDummyData()
        {
            _allItems = new List<KasbonItem>
            {
                new KasbonItem { Tanggal="05 Jan 2026", Jumlah="Rp 1.000.000", Keperluan="Biaya Rumah Sakit", Tenor="3 Bln", Cicilan="Rp 333.333", Status="Pending", StatusBgColor="Orange" },
                new KasbonItem { Tanggal="12 Des 2025", Jumlah="Rp 500.000", Keperluan="Perbaikan Motor", Tenor="1 Bln", Cicilan="Rp 500.000", Status="Lunas", StatusBgColor="Green" },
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
                    query = query.Where(x => (x.Keperluan?.ToLower().Contains(search) ?? false));
                }
            }

            dgKasbon.ItemsSource = query.ToList();
        }

        private void OnSearchChanged(object sender, TextChangedEventArgs e)
        {
            RefreshData();
        }

        private void BtnAjukan_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Fitur Form Pengajuan Kasbon akan segera hadir!", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public class KasbonItem
        {
            public string? Tanggal { get; set; }
            public string? Jumlah { get; set; }
            public string? Keperluan { get; set; }
            public string? Tenor { get; set; }
            public string? Cicilan { get; set; }
            public string? Status { get; set; }
            public string? StatusBgColor { get; set; }
        }
    }
}