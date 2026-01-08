using System;
using System.Windows;
using System.Windows.Controls;

namespace HRSystem.Views
{
    public partial class ResignView : UserControl
    {
        public ResignView()
        {
            InitializeComponent();
        }

        private void BtnKirim_Click(object sender, RoutedEventArgs e)
        {
            // 1. Validasi Input Kosong
            if (DpTanggalTerakhir.SelectedDate == null)
            {
                ShowError("Mohon pilih tanggal terakhir bekerja.");
                return;
            }

            if (CmbAlasan.SelectedItem == null)
            {
                ShowError("Mohon pilih kategori alasan resign.");
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtDetail.Text))
            {
                ShowError("Mohon isi detail alasan pengunduran diri.");
                return;
            }

            // 2. Validasi 30 Hari (One Month Notice)
            // Hitung selisih hari dari SEKARANG sampai TANGGAL TERAKHIR
            TimeSpan selisih = DpTanggalTerakhir.SelectedDate.Value - DateTime.Now;

            if (selisih.TotalDays < 30)
            {
                var confirmNotice = MessageBox.Show(
                    "Tanggal yang Anda pilih kurang dari 30 hari (One Month Notice Rule). Apakah Anda yakin ingin tetap mengajukan?",
                    "Peringatan Kebijakan",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (confirmNotice == MessageBoxResult.No) return;
            }

            // 3. Konfirmasi Final
            var result = MessageBox.Show(
                "Apakah Anda yakin ingin mengirim permohonan resign ini? Data tidak dapat dibatalkan setelah dikirim.",
                "Konfirmasi Pengiriman",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // TODO: Di sini masukkan kode untuk simpan ke Database

                MessageBox.Show("Permohonan resign berhasil dikirim ke HRD.", "Sukses", MessageBoxButton.OK, MessageBoxImage.Information);
                // Reset Form
                DpTanggalTerakhir.SelectedDate = null;
                CmbAlasan.SelectedIndex = -1;
                TxtDetail.Clear();
            }
        }

        private void BtnBatal_Click(object sender, RoutedEventArgs e)
        {
             // Reset Form
             DpTanggalTerakhir.SelectedDate = null;
             CmbAlasan.SelectedIndex = -1;
             TxtDetail.Clear();
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Validasi Gagal", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}