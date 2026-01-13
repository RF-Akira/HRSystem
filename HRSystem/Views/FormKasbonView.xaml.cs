using HRSystem.Models;
using MySql.Data.MySqlClient; // Library Database
using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace HRSystem.Views
{
    public partial class FormKasbonView : Window
    {
        private User _currentUser;
        private const string ConnectionString = "server=localhost;user=root;password=;database=hrsystem";

        public FormKasbonView(User user)
        {
            InitializeComponent();
            _currentUser = user;

            // Event Handler untuk Update Otomatis Estimasi
            CmbTenor.SelectionChanged += HitungEstimasi;
            TxtNominal.TextChanged += HitungEstimasi;
        }

        private void TxtNominal_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void HitungEstimasi(object sender, EventArgs e)
        {
            if (long.TryParse(TxtNominal.Text, out long nominal) &&
                CmbTenor.SelectedItem is ComboBoxItem selectedItem &&
                selectedItem.Content != null)
            {
                string textBulan = selectedItem.Content.ToString() ?? "1";
                int bulan = int.Parse(textBulan.Split(' ')[0]);

                long cicilan = nominal / bulan;
                TxtEstimasi.Text = "Rp " + cicilan.ToString("N0");
            }
            else
            {
                TxtEstimasi.Text = "Rp 0";
            }
        }

        private void BtnKirim_Click(object sender, RoutedEventArgs e)
        {
            // 1. Validasi
            if (string.IsNullOrWhiteSpace(TxtNominal.Text) ||
                CmbTenor.SelectedItem == null ||
                string.IsNullOrWhiteSpace(TxtKeperluan.Text))
            {
                MessageBox.Show("Mohon lengkapi data pengajuan.", "Peringatan");
                return;
            }

            if (CmbTenor.SelectedItem is not ComboBoxItem selectedItem || selectedItem.Content == null) return;

            // 2. Ambil Data
            decimal nominal = decimal.Parse(TxtNominal.Text);
            string tenor = selectedItem.Content.ToString() ?? "1 Bulan";
            string keperluan = TxtKeperluan.Text;

            // Format Keterangan: [Tenor: 6 Bulan] Keperluan Bla Bla
            string keteranganFinal = $"[Tenor: {tenor}] {keperluan}";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();

                    // 3. Simpan ke Tabel 'pengajuan'
                    string sql = @"INSERT INTO pengajuan 
                                   (user_id, jenis, tanggal_mulai, nominal, keterangan, status) 
                                   VALUES (@uid, 'Kasbon', @tgl, @nom, @ket, 'Pending')";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", _currentUser.Id);
                        cmd.Parameters.AddWithValue("@tgl", DateTime.Now.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@nom", nominal);        // Simpan Nominal (DECIMAL)
                        cmd.Parameters.AddWithValue("@ket", keteranganFinal); // Simpan Detail (TEXT)

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Pengajuan Kasbon Berhasil!", "Sukses", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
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