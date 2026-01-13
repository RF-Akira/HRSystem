using HRSystem.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Linq;

namespace HRSystem.Views
{
    public partial class CutiView : Window
    {
        private User? _currentUser;
        private const string ConnectionString = "server=localhost;user=root;password=;database=hrsystem";

        private List<CutiViewModel> _masterDataList = new List<CutiViewModel>();

        public CutiView(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadRiwayatCuti();
        }

        private void LoadRiwayatCuti()
        {
            if (_currentUser == null) return;
            _masterDataList.Clear();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();

                    // Ambil data Cuti/Sakit/Izin
                    string sql = @"SELECT * FROM pengajuan 
                                   WHERE user_id=@uid 
                                   AND (jenis LIKE '%Cuti%' OR jenis LIKE '%Sakit%' OR jenis LIKE '%Izin%') 
                                   ORDER BY tanggal_mulai DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", _currentUser.Id);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string jenis = reader.GetString("jenis");
                                string status = reader.GetString("status");
                                string alasan = reader.IsDBNull(reader.GetOrdinal("keterangan")) ? "-" : reader.GetString("keterangan");

                                DateTime tglMulai = reader.GetDateTime("tanggal_mulai");

                                // Cek tanggal selesai
                                DateTime tglSelesai = tglMulai;
                                if (!reader.IsDBNull(reader.GetOrdinal("tanggal_selesai")))
                                {
                                    tglSelesai = reader.GetDateTime("tanggal_selesai");
                                }

                                // --- PERBAIKAN RUMUS DURASI ---
                                // Menghitung selisih murni (Tanpa +1)
                                // Contoh: Tgl 14 - Tgl 13 = 1 Hari
                                int durasiHari = (tglSelesai - tglMulai).Days;

                                // Safety Check: Jika user pilih tanggal yang sama (13 ke 13), hasilnya 0.
                                // Kita ubah jadi 1 agar tidak aneh ("0 Hari").
                                if (durasiHari == 0)
                                {
                                    durasiHari = 1;
                                }

                                string durasiStr = $"{durasiHari} Hari";

                                // Warna Status
                                string warnaStatus = "#808080";
                                if (status == "Approved") warnaStatus = "#4CAF50";
                                if (status == "Rejected") warnaStatus = "#F44336";
                                if (status == "Pending") warnaStatus = "#FF9800";

                                _masterDataList.Add(new CutiViewModel
                                {
                                    Jenis = jenis,
                                    TglMulai = tglMulai.ToString("dd MMM yyyy"),
                                    TglSelesai = tglSelesai.ToString("dd MMM yyyy"),
                                    Durasi = durasiStr,
                                    Alasan = alasan,
                                    Status = status,
                                    WarnaStatus = warnaStatus
                                });
                            }
                        }
                    }
                }

                // Tampilkan ke Grid
                DaftarCutiGrid.ItemsSource = _masterDataList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message);
            }
        }

        // --- FILTER TOMBOL ---
        private void BtnFilter_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button btn && btn.Tag is string filterType)
            {
                if (filterType == "Semua")
                {
                    DaftarCutiGrid.ItemsSource = _masterDataList;
                }
                else
                {
                    var hasilFilter = _masterDataList
                        .Where(x => x.Jenis != null && x.Jenis.Contains(filterType))
                        .ToList();
                    DaftarCutiGrid.ItemsSource = hasilFilter;
                }
            }
        }

        // --- TOMBOL AJUKAN BARU ---
        private void BtnAjukan_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null) return;

            FormCutiView form = new FormCutiView(_currentUser);
            if (form.ShowDialog() == true) // Jika berhasil submit
            {
                LoadRiwayatCuti(); // Refresh data
            }
        }
    }

    public class CutiViewModel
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