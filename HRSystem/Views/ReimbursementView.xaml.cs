using HRSystem.Data;
using HRSystem.Models;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Text.RegularExpressions;

namespace HRSystem.Views
{
    public partial class ReimbursementView : UserControl
    {
        private User _currentUser;

        public ReimbursementView(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadData();
        }

        public void LoadData()
        {
            if (_currentUser == null) return;

            var rawData = DatabaseHelper.GetPengajuanByUser(_currentUser.Id);
            var dataReimburse = rawData.FindAll(x => x.Tipe == "Reimbursement");

            var listTampilan = new List<ReimbursementItem>();

            // Statistik Variables
            long totalNominal = 0;
            int pendingCount = 0;
            string lastStatus = "-";

            if (dataReimburse.Count > 0) lastStatus = dataReimburse[0].Status ?? "-";

            foreach (var item in dataReimburse)
            {
                string rawInfo = item.Keterangan ?? "";

                // Default Value
                string nominalStr = "-";
                string kategori = "-";
                string keterangan = rawInfo;
                long nominalAngka = 0;

                // Pecah Data: "NOMINAL|KATEGORI|KETERANGAN"
                if (rawInfo.Contains("|"))
                {
                    var parts = rawInfo.Split('|');
                    if (parts.Length >= 3)
                    {
                        nominalStr = parts[0];
                        kategori = parts[1];
                        keterangan = parts[2];

                        // Bersihkan Rp untuk hitung total
                        string bersih = Regex.Replace(nominalStr, "[^0-9]", "");
                        long.TryParse(bersih, out nominalAngka);
                    }
                }

                // Hitung Statistik
                if (item.Status == "Pending") pendingCount++;
                if (item.Status != "Ditolak") totalNominal += nominalAngka;

                listTampilan.Add(new ReimbursementItem
                {
                    Id = item.Id,
                    Tanggal = item.Tanggal,
                    Nominal = nominalStr,
                    Kategori = kategori,
                    Keterangan = keterangan,
                    Status = item.Status,
                    StatusBgColor = new Pengajuan { Status = item.Status }.StatusColor
                });
            }

            dgReimburse.ItemsSource = listTampilan;

            // Update Kartu Statistik
            TxtTotalKlaim.Text = "Rp " + totalNominal.ToString("N0");
            TxtPending.Text = pendingCount.ToString();
            TxtStatus.Text = lastStatus;
        }

        private void BtnAjukan_Click(object sender, RoutedEventArgs e)
        {
            var form = new FormReimbursementView(_currentUser);
            bool? result = form.ShowDialog();
            if (result == true) LoadData();
        }

        private void BtnHapus_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                if (MessageBox.Show("Yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    if (DatabaseHelper.DeletePengajuan(id))
                    {
                        LoadData();
                        MessageBox.Show("Data dihapus.");
                    }
                }
            }
        }

        // ViewModel Khusus Reimbursement
        public class ReimbursementItem
        {
            public int Id { get; set; }
            public string? Tanggal { get; set; }
            public string? Nominal { get; set; }
            public string? Kategori { get; set; }
            public string? Keterangan { get; set; }
            public string? Status { get; set; }
            public string? StatusBgColor { get; set; }
        }
    }
}