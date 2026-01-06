using HRSystem.Data;
using HRSystem.Models;
using System.Collections.Generic;
using System.Windows;
using System.Linq;
using System;

namespace HRSystem.Views
{
    public partial class LemburView : Window
    {
        private User _currentUser;

        public LemburView(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadRiwayatLembur();
        }

        private void LoadRiwayatLembur()
        {
            if (_currentUser == null) return;

            // 1. Ambil data dari database
            var rawData = DatabaseHelper.GetPengajuanByUser(_currentUser.Id);
            var dataLembur = rawData.FindAll(x => x.Tipe == "Lembur");

            // --- VARIABEL STATISTIK ---
            double totalJamSemua = 0;
            int totalPending = 0;
            double estimasiKompensasi = 0;
            double ratePerJam = 50000; // Contoh: Rp 50.000 per jam

            var listTampilan = new List<LemburViewModel>();

            foreach (var item in dataLembur)
            {
                string rawKet = item.Keterangan ?? "";

                string jamMulai = "-";
                string jamSelesai = "-";
                string totalJamStr = "0";
                double totalJamAngka = 0;
                string alasan = rawKet;

                // Parsing Data (Format DB: "18:00 - 22:00 (4 Jam) | Alasan")
                if (rawKet.Contains("|"))
                {
                    var parts = rawKet.Split('|');
                    string waktuPart = parts[0].Trim();
                    alasan = parts.Length > 1 ? parts[1].Trim() : "";

                    if (waktuPart.Contains("-") && waktuPart.Contains("(") && waktuPart.Contains(")"))
                    {
                        var timeParts = waktuPart.Split('(');
                        string rangeJam = timeParts[0].Trim();
                        totalJamStr = timeParts[1].Replace(")", "").Replace("Jam", "").Trim();

                        // Konversi ke angka untuk statistik
                        double.TryParse(totalJamStr, out totalJamAngka);

                        var rangeParts = rangeJam.Split('-');
                        if (rangeParts.Length >= 2)
                        {
                            jamMulai = rangeParts[0].Trim();
                            jamSelesai = rangeParts[1].Trim();
                        }
                    }
                }

                // Hitung Statistik
                totalJamSemua += totalJamAngka;
                if (item.Status == "Pending")
                {
                    totalPending++;
                }

                // Estimasi Uang Lembur (Total Jam * Rate)
                double uang = totalJamAngka * ratePerJam;
                estimasiKompensasi += uang;

                listTampilan.Add(new LemburViewModel
                {
                    Tanggal = item.Tanggal,
                    JamMulai = jamMulai,
                    JamSelesai = jamSelesai,
                    TotalJam = totalJamAngka + " Jam",
                    Alasan = alasan,
                    Kompensasi = "Rp " + uang.ToString("N0"), // Format Rupiah
                    Status = item.Status,
                    StatusBgColor = new Pengajuan { Status = item.Status }.StatusColor
                });
            }

            dgLembur.ItemsSource = listTampilan;

            // --- UPDATE TAMPILAN KARTU STATISTIK ---
            TxtTotalJam.Text = totalJamSemua + " Jam";
            TxtPending.Text = totalPending.ToString();
            TxtKompensasi.Text = "Rp " + estimasiKompensasi.ToString("N0");
        }

        private void BtnAjukan_Click(object sender, RoutedEventArgs e)
        {
            var form = new FormLemburView(_currentUser);
            bool? result = form.ShowDialog();

            if (result == true)
            {
                LoadRiwayatLembur();
            }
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