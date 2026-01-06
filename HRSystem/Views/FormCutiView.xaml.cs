using HRSystem.Data;
using HRSystem.Models;
using System;
using System.Windows;
using System.Windows.Controls;

namespace HRSystem.Views
{
    public partial class FormCutiView : Window
    {
        private User _currentUser;

        public FormCutiView(User user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        private void BtnKirim_Click(object sender, RoutedEventArgs e)
        {
            // 1. Validasi Input Kosong
            if (CmbJenisCuti.SelectedItem == null ||
                DpTglMulai.SelectedDate == null ||
                DpTglSelesai.SelectedDate == null ||
                string.IsNullOrWhiteSpace(TxtAlasan.Text))
            {
                MessageBox.Show("Mohon lengkapi semua data formulir.", "Peringatan", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Validasi Logika Tanggal
            DateTime tglMulai = DpTglMulai.SelectedDate.Value;
            DateTime tglSelesai = DpTglSelesai.SelectedDate.Value;

            if (tglSelesai < tglMulai)
            {
                MessageBox.Show("Tanggal Selesai tidak boleh lebih awal dari Tanggal Mulai.", "Kesalahan Tanggal", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Hitung Durasi (Opsional, untuk info saja)
            int durasi = (tglSelesai - tglMulai).Days + 1; // +1 agar inklusif

            // 3. Siapkan Data
            string jenis = (CmbJenisCuti.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Cuti";
            string nama = _currentUser.FullName ?? "Pegawai";
            string alasan = TxtAlasan.Text;

            // FORMAT GABUNGAN TANGGAL: "10 Jan - 12 Jan 2026 (3 Hari)"
            string tanggalGabungan;
            if (tglMulai == tglSelesai)
            {
                // Jika cuma 1 hari
                tanggalGabungan = tglMulai.ToString("dd MMM yyyy");
            }
            else
            {
                // Jika rentang tanggal
                tanggalGabungan = $"{tglMulai:dd MMM} - {tglSelesai:dd MMM yyyy} ({durasi} Hari)";
            }

            // 4. Simpan ke Database
            // Parameter 'tanggal' diisi string gabungan tadi
            bool sukses = DatabaseHelper.AddPengajuan(_currentUser.Id, nama, jenis, alasan, tanggalGabungan);

            if (sukses)
            {
                MessageBox.Show($"Pengajuan Cuti ({durasi} Hari) berhasil dikirim!", "Sukses", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("Gagal menyimpan data ke database.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBatal_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}