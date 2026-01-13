using HRSystem.Models;
using MySql.Data.MySqlClient; // Library Database
using System.Windows;
using System.Windows.Controls;

namespace HRSystem.Views
{
    // Ubah dari UserControl menjadi Window karena ini dibuka sebagai jendela baru
    public partial class ReimbursementView : Window
    {
        private User _currentUser;
        private const string ConnectionString = "server=localhost;user=root;password=;database=hrsystem";

        public ReimbursementView(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadData();
        }

        public void LoadData()
        {
            if (_currentUser == null) return;

            var listTampilan = new List<ReimbursementItem>();

            // Variabel Statistik
            decimal totalNominal = 0;
            int pendingCount = 0;
            string lastStatus = "-";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    // Ambil data dari tabel 'pengajuan' khusus Reimbursement
                    string sql = "SELECT * FROM pengajuan WHERE user_id=@uid AND jenis='Reimbursement' ORDER BY tanggal_mulai DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", _currentUser.Id);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = reader.GetInt32("id");
                                string status = reader.GetString("status");
                                string keterangan = reader.IsDBNull(reader.GetOrdinal("keterangan")) ? "-" : reader.GetString("keterangan");
                                decimal nominal = reader.GetDecimal("nominal");
                                DateTime tgl = reader.GetDateTime("tanggal_mulai");

                                // Statistik
                                if (status == "Pending") pendingCount++;
                                if (status != "Rejected") totalNominal += nominal;
                                lastStatus = status;

                                // Warna Status
                                string warnaStatus = "#808080"; // Default
                                if (status == "Approved") warnaStatus = "#4CAF50"; // Green
                                if (status == "Rejected") warnaStatus = "#F44336"; // Red
                                if (status == "Pending") warnaStatus = "#FF9800";  // Orange

                                listTampilan.Add(new ReimbursementItem
                                {
                                    Id = id,
                                    Tanggal = tgl.ToString("dd MMM yyyy"),
                                    Nominal = "Rp " + nominal.ToString("N0"),
                                    Keterangan = keterangan,
                                    Status = status,
                                    StatusBgColor = warnaStatus,
                                    // Kategori diset default dulu karena belum ada di DB
                                    Kategori = "Umum"
                                });
                            }
                        }
                    }
                }

                // Bind ke DataGrid
                dgReimburse.ItemsSource = listTampilan;

                // Update Statistik UI
                if (TxtTotalKlaim != null) TxtTotalKlaim.Text = "Rp " + totalNominal.ToString("N0");
                if (TxtPending != null) TxtPending.Text = pendingCount.ToString();
                if (TxtStatus != null) TxtStatus.Text = lastStatus;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message);
            }
        }

        // Tombol Ajukan Baru
        private void BtnAjukan_Click(object sender, RoutedEventArgs e)
        {
            
            var form = new FormReimbursementView(_currentUser);
            bool? result = form.ShowDialog(); 

            
            LoadData();
        }

        // Tombol Hapus (Optional)
        private void BtnHapus_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                if (MessageBox.Show("Yakin ingin membatalkan klaim ini?", "Konfirmasi", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                        {
                            conn.Open();
                            string sql = "DELETE FROM pengajuan WHERE id=@id";
                            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        LoadData();
                        MessageBox.Show("Data dihapus.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        // Form Input Logic (Jika form input ada di window ini)
        private void BtnKirim_Click(object sender, RoutedEventArgs e)
        {
            // Pastikan Anda punya TextBox txtNominal, DatePicker dpTanggal, TextBox txtAlasan di XAML
            // Kode ini menimpa logika 'BtnAjukan_Click' jika form input ada di satu layar

            /* -- SILAKAN UNCOMMENT JIKA INGIN MENGAKTIFKAN FORM INPUT DISINI --
            if (dpTanggal.SelectedDate == null || string.IsNullOrWhiteSpace(txtNominal.Text)) {
                MessageBox.Show("Isi data dengan lengkap."); return;
            }
            
            if (!decimal.TryParse(txtNominal.Text, out decimal nom)) {
                MessageBox.Show("Nominal harus angka."); return;
            }

            // ... (Logika INSERT ke database sama seperti contoh sebelumnya) ...
            */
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