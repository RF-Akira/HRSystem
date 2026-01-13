using HRSystem.Models;
using MySql.Data.MySqlClient; // Library Database
using System;
using System.Windows;
using System.Windows.Controls;

namespace HRSystem.Views
{
    public partial class ResignView : Window
    {
        private User _currentUser;

        // Konfigurasi Database
        private const string ConnectionString = "server=localhost;user=root;password=;database=hrsystem";

        public ResignView(User user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        private void BtnKirim_Click(object sender, RoutedEventArgs e)
        {
            // 1. Validasi Input
            if (DpTanggalTerakhir.SelectedDate == null ||
                CmbAlasan.SelectedItem == null ||
                string.IsNullOrWhiteSpace(TxtDetail.Text))
            {
                MessageBox.Show("Mohon lengkapi tanggal, alasan utama, dan detail resign.", "Peringatan");
                return;
            }

            // 2. Siapkan Data
            string tanggal = DpTanggalTerakhir.SelectedDate.Value.ToString("yyyy-MM-dd");

            // Ambil teks dari ComboBox (Handle jika isinya ComboBoxItem)
            string alasanUtama = CmbAlasan.Text;
            if (CmbAlasan.SelectedItem is ComboBoxItem item)
            {
                alasanUtama = item.Content.ToString() ?? "-";
            }

            string detail = TxtDetail.Text;

            // Format Keterangan: "[Pindah Domisili] Saya akan pindah ke..."
            string keteranganFinal = $"[{alasanUtama}] {detail}";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();

                    // 3. Query Insert ke Tabel 'pengajuan' (Jenis = 'Resign')
                    // Nominal diisi 0 karena Resign tidak melibatkan uang cair
                    string sql = @"INSERT INTO pengajuan 
                                   (user_id, jenis, tanggal_mulai, keterangan, status, nominal) 
                                   VALUES (@uid, 'Resign', @tgl, @ket, 'Pending', 0)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", _currentUser.Id);
                        cmd.Parameters.AddWithValue("@tgl", tanggal); // Tanggal Terakhir Bekerja
                        cmd.Parameters.AddWithValue("@ket", keteranganFinal); // Alasan Lengkap

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Permintaan Resign Berhasil Diajukan.\nMenunggu persetujuan Admin.", "Sukses", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan data: " + ex.Message, "Error Database", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBatal_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}