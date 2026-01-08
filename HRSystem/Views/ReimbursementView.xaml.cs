using System.Windows.Controls;

namespace HRSystem.Views
{
    public partial class ReimbursementView : UserControl
    {
        public ReimbursementView()
        {
            InitializeComponent();
            LoadDummyData();
        }

        private void LoadDummyData()
        {
            // Data dummy dengan warna konsisten (Hijau/Merah/Oranye)
            var list = new List<ReimbursementItem>
            {
                new ReimbursementItem { Tanggal="18 Nov 2025", Kategori="Transport", Jumlah="Rp 150.000", Deskripsi="Transport meeting klien", Status="Disetujui", StatusBgColor="Green" },
                new ReimbursementItem { Tanggal="17 Nov 2025", Kategori="Makan", Jumlah="Rp 200.000", Deskripsi="Makan bersama klien", Status="Pending", StatusBgColor="Orange" },
                new ReimbursementItem { Tanggal="16 Nov 2025", Kategori="Parkir", Jumlah="Rp 25.000", Deskripsi="Parkir kantor cabang", Status="Disetujui", StatusBgColor="Green" },
                new ReimbursementItem { Tanggal="15 Nov 2025", Kategori="Alat Tulis", Jumlah="Rp 85.000", Deskripsi="Pembelian supplies", Status="Ditolak", StatusBgColor="Red" },
            };

            dgReimbursement.ItemsSource = list;
        }

        // PERBAIKAN: Tambahkan '?' di sini agar valid
        public class ReimbursementItem
        {
            public string? Tanggal { get; set; }
            public string? Kategori { get; set; }
            public string? Jumlah { get; set; }
            public string? Deskripsi { get; set; }
            public string? Status { get; set; }
            public string? StatusBgColor { get; set; }
        }
    }
}