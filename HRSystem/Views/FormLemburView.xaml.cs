using HRSystem.Models;
using MySql.Data.MySqlClient;
using System;
using System.Windows;

namespace HRSystem.Views
{
    public partial class FormLemburView : Window
    {
        private User _currentUser;
        private const string ConnectionString = "server=localhost;user=root;password=;database=hrsystem";

        public FormLemburView(User user)
        {
            InitializeComponent();
            _currentUser = user;
            DpTanggal.SelectedDate = DateTime.Today; // Default Hari Ini
        }

        private void BtnKirim_Click(object sender, RoutedEventArgs e)
        {
            // 1. Validasi Input
            if (DpTanggal.SelectedDate == null || TpMulai.SelectedTime == null || TpSelesai.SelectedTime == null || string.IsNullOrWhiteSpace(TxtAlasan.Text))
            {
                MessageBox.Show("Mohon lengkapi semua data lembur.", "Peringatan", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Format Keterangan: [18:00 - 20:00] Mengerjakan Laporan
            // Format ini PENTING agar bisa dibaca otomatis oleh sistem Admin & Tabel Pegawai
            DateTime jamMulai = TpMulai.SelectedTime.Value;
            DateTime jamSelesai = TpSelesai.SelectedTime.Value;

            string formatJam = $"[{jamMulai:HH:mm} - {jamSelesai:HH:mm}]";
            string keteranganFinal = $"{formatJam} {TxtAlasan.Text}";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();

                    // 3. Simpan ke Database (UPDATE: Tambah created_at)
                    // created_at = NOW() penting agar jam input tercatat real-time
                    string sql = @"INSERT INTO pengajuan 
                                   (user_id, jenis, tanggal_mulai, keterangan, status, nominal, created_at) 
                                   VALUES (@uid, 'Lembur', @tgl, @ket, 'Pending', 0, NOW())";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", _currentUser.Id);
                        cmd.Parameters.AddWithValue("@tgl", DpTanggal.SelectedDate.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@ket", keteranganFinal);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Pengajuan Lembur Berhasil!", "Sukses", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true; // Sinyal ke window sebelumnya untuk refresh tabel
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Database: " + ex.Message);
            }
        }

        private void BtnBatal_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}