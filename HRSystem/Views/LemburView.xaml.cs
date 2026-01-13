using HRSystem.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;

namespace HRSystem.Views
{
    public partial class LemburView : Window
    {
        private User _currentUser;
        private const string ConnectionString = "server=localhost;user=root;password=;database=hrsystem";

        public LemburView(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadRiwayatLembur();
        }

        private void LoadRiwayatLembur()
        {
            if (_currentUser == null) return;

            var listTampilan = new List<LemburViewModel>();
            int totalPengajuan = 0;
            int totalPending = 0;
            decimal totalUangLembur = 0; // 1. Variabel Penampung Total Uang

            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT * FROM pengajuan WHERE user_id=@uid AND jenis='Lembur' ORDER BY created_at DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", _currentUser.Id);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                totalPengajuan++;
                                string status = reader.GetString("status");
                                if (status == "Pending") totalPending++;

                                DateTime tgl = reader.GetDateTime("tanggal_mulai");
                                string rawKet = reader.IsDBNull(reader.GetOrdinal("keterangan")) ? "-" : reader.GetString("keterangan");

                                // Ambil Nominal
                                decimal nominal = 0;
                                try { nominal = reader.GetDecimal("nominal"); } catch { }

                                // 2. Tambahkan ke Total Uang (Hanya jika ada nominalnya)
                                totalUangLembur += nominal;

                                string textKompensasi = nominal > 0 ? $"Rp {nominal:N0}" : "-";

                                // Parsing Jam
                                string jamMulai = "-", jamSelesai = "-", totalJam = "-", alasanMurni = rawKet;
                                var match = Regex.Match(rawKet, @"\[(\d{2}:\d{2})\s*-\s*(\d{2}:\d{2})\]\s*(.*)");

                                if (match.Success)
                                {
                                    jamMulai = match.Groups[1].Value;
                                    jamSelesai = match.Groups[2].Value;
                                    alasanMurni = match.Groups[3].Value;

                                    if (TimeSpan.TryParse(jamMulai, out TimeSpan t1) && TimeSpan.TryParse(jamSelesai, out TimeSpan t2))
                                    {
                                        double durasi = (t2 - t1).TotalHours;
                                        if (durasi < 0) durasi += 24;
                                        totalJam = $"{durasi:F1} Jam";
                                    }
                                }

                                string warnaStatus = "#808080";
                                if (status == "Approved") warnaStatus = "#4CAF50";
                                if (status == "Rejected") warnaStatus = "#F44336";
                                if (status == "Pending") warnaStatus = "#FF9800";

                                listTampilan.Add(new LemburViewModel
                                {
                                    Tanggal = tgl.ToString("dd MMM yyyy"),
                                    JamMulai = jamMulai,
                                    JamSelesai = jamSelesai,
                                    TotalJam = totalJam,
                                    Alasan = alasanMurni,
                                    Kompensasi = textKompensasi,
                                    Status = status,
                                    StatusBgColor = warnaStatus
                                });
                            }
                        }
                    }
                }
                dgLembur.ItemsSource = listTampilan;

                // Update Statistik Header
                if (TxtTotalJam != null) TxtTotalJam.Text = totalPengajuan + " Kali";
                if (TxtPending != null) TxtPending.Text = totalPending.ToString();

                // 3. Tampilkan Total Uang di Header
                if (TxtKompensasi != null)
                {
                    TxtKompensasi.Text = totalUangLembur > 0 ? $"Rp {totalUangLembur:N0}" : "-";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message);
            }
        }

        private void BtnAjukan_Click(object sender, RoutedEventArgs e)
        {
            var form = new FormLemburView(_currentUser);
            if (form.ShowDialog() == true)
            {
                LoadRiwayatLembur();
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    public class LemburViewModel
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