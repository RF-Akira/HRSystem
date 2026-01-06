using HRSystem.Data;
using HRSystem.Models;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Linq; // Untuk FindAll
using System.Text.RegularExpressions; // Untuk parsing angka

namespace HRSystem.Views
{
    public partial class KasbonView : Window
    {
        private User _currentUser;

        public KasbonView(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadRiwayatKasbon();
        }

        private void LoadRiwayatKasbon()
        {
            if (_currentUser == null) return;

            // 1. Ambil data dari DB
            var rawData = DatabaseHelper.GetPengajuanByUser(_currentUser.Id);
            var dataKasbon = rawData.FindAll(x => x.Tipe == "Kasbon");

            var listTampilan = new List<KasbonItem>();

            // Variabel Statistik
            long limitTotal = 5000000; // Limit Default 5 Juta
            long kasbonAktif = 0;
            string statusTerakhir = "-";

            // Ambil status item pertama (paling baru) jika ada
            if (dataKasbon.Count > 0)
            {
                statusTerakhir = dataKasbon[0].Status ?? "-";
            }

            foreach (var item in dataKasbon)
            {
                string rawInfo = item.Keterangan ?? "";

                // Default values
                string nominalStr = "-";
                string tenor = "-";
                string cicilanStr = "-";
                string keperluan = rawInfo;
                long nominalAngka = 0;

                // 2. PECAH DATA (Format: "NOMINAL|TENOR|CICILAN|KEPERLUAN")
                if (rawInfo.Contains("|"))
                {
                    var parts = rawInfo.Split('|');
                    if (parts.Length >= 4)
                    {
                        nominalStr = parts[0]; // "Rp 5.000.000"
                        tenor = parts[1];
                        cicilanStr = parts[2];
                        keperluan = parts[3];

                        // Bersihkan string Rupiah menjadi angka murni untuk perhitungan
                        string bersih = Regex.Replace(nominalStr, "[^0-9]", "");
                        long.TryParse(bersih, out nominalAngka);
                    }
                }

                // 3. Hitung Kasbon Aktif
                // Jika status bukan "Ditolak" dan bukan "Lunas", anggap aktif (mengurangi limit)
                if (item.Status != "Ditolak" && item.Status != "Lunas")
                {
                    kasbonAktif += nominalAngka;
                }

                listTampilan.Add(new KasbonItem
                {
                    Tanggal = item.Tanggal,
                    Jumlah = nominalStr,
                    Tenor = tenor,
                    Cicilan = cicilanStr,
                    Keperluan = keperluan,
                    Status = item.Status,
                    StatusBgColor = new Pengajuan { Status = item.Status }.StatusColor
                });
            }

            dgKasbon.ItemsSource = listTampilan;

            // 4. Update UI Kartu Statistik
            TxtKasbonAktif.Text = "Rp " + kasbonAktif.ToString("N0");

            long sisaLimit = limitTotal - kasbonAktif;
            if (sisaLimit < 0) sisaLimit = 0; // Jaga-jaga
            TxtLimit.Text = "Rp " + sisaLimit.ToString("N0");

            TxtStatus.Text = statusTerakhir;
        }

        // Event Tombol "+ Ajukan Kasbon"
        private void BtnAjukanHeader_Click(object sender, RoutedEventArgs e)
        {
            // Buka Form Input Kasbon
            var form = new FormKasbonView(_currentUser);
            bool? result = form.ShowDialog();

            if (result == true)
            {
                LoadRiwayatKasbon(); // Refresh tabel & statistik setelah simpan
            }
        }

        // Model khusus tabel ini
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