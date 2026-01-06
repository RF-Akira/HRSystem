using System.Collections.Generic;
using System.Windows.Controls;

// PENTING: Namespace harus HRSystem.Views agar DashboardPegawai bisa membacanya
namespace HRSystem.Views
{
    public partial class CutiView : UserControl
    {
        public CutiView()
        {
            InitializeComponent();
            LoadDummyData();
        }

        private void LoadDummyData()
        {
            var dataCuti = new List<CutiItem>
            {
                new CutiItem
                {
                    Jenis = "Cuti Tahunan",
                    TglMulai = "15 Nov 2025",
                    TglSelesai = "20 Nov 2025",
                    Durasi = "6 hari",
                    Alasan = "Liburan keluarga",
                    Status = "Pending",
                    WarnaStatus = "#AB47BC" // Ungu (sesuai gambar)
                },
                new CutiItem
                {
                    Jenis = "Sakit",
                    TglMulai = "18 Nov 2025",
                    TglSelesai = "18 Nov 2025",
                    Durasi = "1 hari",
                    Alasan = "Demam tinggi",
                    Status = "Disetujui",
                    WarnaStatus = "#FF1744" // Merah/Pink (sesuai gambar)
                },
                new CutiItem
                {
                    Jenis = "Izin",
                    TglMulai = "19 Nov 2025",
                    TglSelesai = "19 Nov 2025",
                    Durasi = "1 hari",
                    Alasan = "Acara keluarga",
                    Status = "Pending",
                    WarnaStatus = "#AB47BC"
                },
                new CutiItem
                {
                    Jenis = "Cuti Tahunan",
                    TglMulai = "22 Nov 2025",
                    TglSelesai = "25 Nov 2025",
                    Durasi = "4 hari",
                    Alasan = "Mudik",
                    Status = "Ditolak",
                    WarnaStatus = "#D32F2F" // Merah Tua
                },
                new CutiItem
                {
                    Jenis = "Sakit",
                    TglMulai = "10 Nov 2025",
                    TglSelesai = "11 Nov 2025",
                    Durasi = "2 hari",
                    Alasan = "Flu",
                    Status = "Disetujui",
                    WarnaStatus = "#FF1744"
                },
            };

            DaftarCutiGrid.ItemsSource = dataCuti;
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