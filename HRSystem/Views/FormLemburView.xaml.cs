using HRSystem.Data;
using HRSystem.Models;
using System;
using System.Windows;

namespace HRSystem.Views
{
    public partial class FormLemburView : Window
    {
        private User _currentUser;

        public FormLemburView(User user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        private void BtnKirim_Click(object sender, RoutedEventArgs e)
        {
            // 1. Validasi Input
            if (DpTanggal.SelectedDate == null ||
                TpMulai.SelectedTime == null ||
                TpSelesai.SelectedTime == null ||
                string.IsNullOrWhiteSpace(TxtAlasan.Text))
            {
                MessageBox.Show("Mohon lengkapi semua data lembur.", "Peringatan", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Hitung Durasi
            DateTime jamMulai = TpMulai.SelectedTime.Value;
            DateTime jamSelesai = TpSelesai.SelectedTime.Value;

            // Cek jika jam selesai lebih kecil (lembur lewat tengah malam)
            if (jamSelesai < jamMulai)
            {
                jamSelesai = jamSelesai.AddDays(1);
            }

            TimeSpan durasi = jamSelesai - jamMulai;
            double totalJam = Math.Round(durasi.TotalHours, 1);

            if (totalJam <= 0)
            {
                MessageBox.Show("Durasi lembur tidak valid.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // 3. Format Data untuk Database
            // Format: "18:00 - 22:00 (4 Jam) | Mengerjakan Laporan"
            // Kita simpan ini di kolom 'Keterangan' agar bisa di-parse nanti
            string formatWaktu = $"{jamMulai:HH:mm} - {jamSelesai:HH:mm} ({totalJam} Jam)";
            string keteranganLengkap = $"{formatWaktu} | {TxtAlasan.Text}";

            string nama = _currentUser.FullName ?? "Pegawai";
            string tanggal = DpTanggal.SelectedDate.Value.ToString("dd MMM yyyy");

            // 4. Simpan
            bool sukses = DatabaseHelper.AddPengajuan(_currentUser.Id, nama, "Lembur", keteranganLengkap, tanggal);

            if (sukses)
            {
                MessageBox.Show($"Lembur ({totalJam} Jam) berhasil diajukan!", "Sukses", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("Gagal menyimpan data.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBatal_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}