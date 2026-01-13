using HRSystem.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows;

namespace HRSystem.Views
{
    public partial class KasbonView : Window
    {
        private User _currentUser;
        private const string ConnectionString = "server=localhost;user=root;password=;database=hrsystem";

        public KasbonView(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadRiwayatKasbon();
        }

        private void LoadRiwayatKasbon()
        {
            if (_currentUser == null) return;

            var listTampilan = new List<KasbonItem>();
            decimal kasbonAktif = 0;
            decimal limitTotal = 5000000; // Limit 5 Juta
            string statusTerakhir = "-";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT * FROM pengajuan WHERE user_id=@uid AND jenis='Kasbon' ORDER BY tanggal_mulai DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", _currentUser.Id);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string status = reader.GetString("status");
                                string keterangan = reader.IsDBNull(reader.GetOrdinal("keterangan")) ? "-" : reader.GetString("keterangan");
                                decimal nominal = reader.GetDecimal("nominal");
                                DateTime tgl = reader.GetDateTime("tanggal_mulai");

                                // Update Statistik
                                if (status != "Rejected" && status != "Lunas")
                                {
                                    kasbonAktif += nominal;
                                }
                                if (statusTerakhir == "-") statusTerakhir = status; // Ambil yang paling baru

                                string warnaStatus = "#808080";
                                if (status == "Approved") warnaStatus = "#4CAF50";
                                if (status == "Rejected") warnaStatus = "#F44336";
                                if (status == "Pending") warnaStatus = "#FF9800";

                                listTampilan.Add(new KasbonItem
                                {
                                    Tanggal = tgl.ToString("dd MMM yyyy"),
                                    Jumlah = "Rp " + nominal.ToString("N0"),
                                    Keperluan = keterangan,
                                    Status = status,
                                    StatusBgColor = warnaStatus,

                                    // Default (karena detail tenor ada di dalam keterangan)
                                    Tenor = "-",
                                    Cicilan = "-"
                                });
                            }
                        }
                    }
                }

                dgKasbon.ItemsSource = listTampilan;

                // Update Statistik UI
                if (TxtKasbonAktif != null) TxtKasbonAktif.Text = "Rp " + kasbonAktif.ToString("N0");

                decimal sisa = limitTotal - kasbonAktif;
                if (sisa < 0) sisa = 0;
                if (TxtLimit != null) TxtLimit.Text = "Rp " + sisa.ToString("N0");

                if (TxtStatus != null) TxtStatus.Text = statusTerakhir;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message);
            }
        }

        // --- TOMBOL AJUKAN ---
        private void BtnAjukanHeader_Click(object sender, RoutedEventArgs e)
        {
            var form = new FormKasbonView(_currentUser);
            if (form.ShowDialog() == true)
            {
                LoadRiwayatKasbon(); // Refresh
            }
        }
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