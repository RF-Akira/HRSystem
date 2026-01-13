using HRSystem.Models;
using MySql.Data.MySqlClient; // Library Database
using System;
using System.Windows;
using System.Windows.Controls;

namespace HRSystem.Views
{
    public partial class FormCutiView : Window
    {
        private User _currentUser;
        private const string ConnectionString = "server=localhost;user=root;password=;database=hrsystem";

        public FormCutiView(User user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        private void BtnKirim_Click(object sender, RoutedEventArgs e)
        {
            // 1. Validasi Input
            if (CmbJenisCuti.SelectedItem == null ||
                DpTglMulai.SelectedDate == null ||
                DpTglSelesai.SelectedDate == null ||
                string.IsNullOrWhiteSpace(TxtAlasan.Text))
            {
                MessageBox.Show("Mohon lengkapi semua data formulir.", "Peringatan");
                return;
            }

            DateTime tglMulai = DpTglMulai.SelectedDate.Value;
            DateTime tglSelesai = DpTglSelesai.SelectedDate.Value;

            if (tglSelesai < tglMulai)
            {
                MessageBox.Show("Tanggal Selesai tidak boleh lebih awal dari Tanggal Mulai.", "Error");
                return;
            }

            // 2. Siapkan Data
            string jenisCuti = (CmbJenisCuti.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Cuti";
            string alasan = TxtAlasan.Text;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();

                    // 3. Simpan ke Tabel 'pengajuan'
                    // Kita simpan tanggal_mulai DAN tanggal_selesai
                    string sql = @"INSERT INTO pengajuan 
                                   (user_id, jenis, tanggal_mulai, tanggal_selesai, keterangan, status, nominal) 
                                   VALUES (@uid, @jenis, @tgl1, @tgl2, @ket, 'Pending', 0)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", _currentUser.Id);
                        cmd.Parameters.AddWithValue("@jenis", jenisCuti); // 'Cuti Tahunan', 'Sakit', dll
                        cmd.Parameters.AddWithValue("@tgl1", tglMulai.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@tgl2", tglSelesai.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@ket", alasan);

                        cmd.ExecuteNonQuery();
                    }
                }

                int durasi = (tglSelesai - tglMulai).Days + 1;
                MessageBox.Show($"Pengajuan {jenisCuti} ({durasi} Hari) berhasil dikirim!", "Sukses", MessageBoxButton.OK, MessageBoxImage.Information);

                this.DialogResult = true; // Sinyal ke window induk utk refresh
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