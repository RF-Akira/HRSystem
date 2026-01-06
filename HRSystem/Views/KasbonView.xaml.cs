using System.Collections.Generic;
using System.Windows;

namespace HRSystem.Views
{
    public partial class KasbonView : Window
    {
        public KasbonView()
        {
            InitializeComponent();
            dgKasbon.ItemsSource = new List<KasbonItem>
            {
                new KasbonItem { Tanggal="05 Jan 2026", Jumlah="Rp 1.000.000", Keperluan="Biaya Rumah Sakit", Tenor="3 Bln", Cicilan="Rp 333.333", Status="Pending", StatusBgColor="Orange" },
                new KasbonItem { Tanggal="12 Des 2025", Jumlah="Rp 500.000", Keperluan="Perbaikan Motor", Tenor="1 Bln", Cicilan="Rp 500.000", Status="Lunas", StatusBgColor="Green" },
            };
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