using HRSystem.Models;
using MySql.Data.MySqlClient; // Library Database
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace HRSystem.Views
{
    public partial class FormReimbursementView : Window
    {
        private User _currentUser;
        private const string ConnectionString = "server=localhost;user=root;password=;database=hrsystem";

        public FormReimbursementView(User user)
        {
            InitializeComponent();
            _currentUser = user;
            DpTanggal.SelectedDate = DateTime.Today; // Default hari ini
        }

        // Validasi hanya angka saat mengetik
        private void TxtNominal_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void BtnKirim_Click(object sender, RoutedEventArgs e)
        {
            // 1. Validasi Input
            if (DpTanggal.SelectedDate == null ||
                string.IsNullOrWhiteSpace(TxtNominal.Text) ||
                CmbKategori.SelectedItem == null ||
                string.IsNullOrWhiteSpace(TxtKeterangan.Text))
            {
                MessageBox.Show("Mohon lengkapi semua data klaim.", "Peringatan");
                return;
            }

            // 2. Ambil Data dari Form
            if (CmbKategori.SelectedItem is not ComboBoxItem selectedKategori || selectedKategori.Content == null) return;

            // Parsing Nominal (Pastikan Angka)
            if (!decimal.TryParse(TxtNominal.Text, out decimal nominal))
            {
                MessageBox.Show("Nominal harus berupa angka valid.");
                return;
            }

            string kategori = selectedKategori.Content.ToString() ?? "-";
            string detailKet = TxtKeterangan.Text;

            // Gabungkan Kategori dan Keterangan agar Admin tahu ini kategori apa
            // Format: [Transportasi] Naik Grab ke Client
            string keteranganFinal = $"[{kategori}] {detailKet}";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();

                    // 3. Simpan ke Database (Tabel 'pengajuan')
                    string sql = @"INSERT INTO pengajuan 
                                   (user_id, jenis, tanggal_mulai, nominal, keterangan, status) 
                                   VALUES (@uid, 'Reimbursement', @tgl, @nom, @ket, 'Pending')";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", _currentUser.Id);
                        cmd.Parameters.AddWithValue("@tgl", DpTanggal.SelectedDate.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@nom", nominal);        // Masuk kolom DECIMAL
                        cmd.Parameters.AddWithValue("@ket", keteranganFinal); // Masuk kolom TEXT

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Klaim Reimbursement berhasil diajukan!", "Sukses", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true; // Beritahu window induk untuk refresh data
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan data: " + ex.Message, "Error Database");
            }
        }

        private void BtnBatal_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}