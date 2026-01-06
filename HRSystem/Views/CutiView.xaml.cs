using HRSystem.Data;
using HRSystem.Models;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Linq; // Penting untuk fungsi .Where()

namespace HRSystem.Views
{
    public partial class CutiView : UserControl
    {
        private User? _currentUser;

        // Variabel untuk menyimpan SEMUA data asli sebelum difilter
        private List<CutiViewModel> _masterDataList = new List<CutiViewModel>();

        public CutiView()
        {
            InitializeComponent();
        }

        public CutiView(User user) : this()
        {
            _currentUser = user;
            LoadRiwayatCuti();
        }

        private void LoadRiwayatCuti()
        {
            if (_currentUser == null) return;

            var rawData = DatabaseHelper.GetPengajuanByUser(_currentUser.Id);

            var filteredData = rawData.FindAll(x =>
                (x.Tipe != null && x.Tipe.Contains("Cuti")) ||
                (x.Tipe != null && x.Tipe.Contains("Sakit")) ||
                (x.Tipe != null && x.Tipe.Contains("Izin"))
            );

            // Reset Master List
            _masterDataList.Clear();

            foreach (var item in filteredData)
            {
                string rawTgl = item.Tanggal ?? "-";
                string tglMulai = rawTgl;
                string tglSelesai = rawTgl;
                string durasi = "-";

                // Logika Pemecah Tanggal
                if (rawTgl.Contains("(") && rawTgl.Contains(")"))
                {
                    int start = rawTgl.IndexOf("(") + 1;
                    int end = rawTgl.IndexOf(")");
                    durasi = rawTgl.Substring(start, end - start);
                    rawTgl = rawTgl.Substring(0, start - 1).Trim();
                }
                else
                {
                    durasi = "1 Hari";
                }

                if (rawTgl.Contains("-"))
                {
                    var parts = rawTgl.Split('-');
                    if (parts.Length >= 2)
                    {
                        tglMulai = parts[0].Trim();
                        tglSelesai = parts[1].Trim();
                    }
                }

                // Masukkan ke Master List
                _masterDataList.Add(new CutiViewModel
                {
                    Jenis = item.Tipe,
                    TglMulai = tglMulai,
                    TglSelesai = tglSelesai,
                    Durasi = durasi,
                    Alasan = item.Keterangan,
                    Status = item.Status,
                    WarnaStatus = new Pengajuan { Status = item.Status }.StatusColor
                });
            }

            // Tampilkan Semua Data di Awal
            DaftarCutiGrid.ItemsSource = _masterDataList;
        }

        // --- LOGIKA FILTER TOMBOL ---
        private void BtnFilter_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string filterType)
            {
                if (filterType == "Semua")
                {
                    // Tampilkan Semua
                    DaftarCutiGrid.ItemsSource = _masterDataList;
                }
                else
                {
                    // Filter berdasarkan Jenis yang mengandung kata kunci (Cuti/Sakit/Izin)
                    var hasilFilter = _masterDataList
                        .Where(x => x.Jenis != null && x.Jenis.Contains(filterType))
                        .ToList();

                    DaftarCutiGrid.ItemsSource = hasilFilter;
                }
            }
        }

        private void BtnAjukan_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null) return;

            FormCutiView form = new FormCutiView(_currentUser);
            bool? result = form.ShowDialog();

            if (result == true)
            {
                LoadRiwayatCuti();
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