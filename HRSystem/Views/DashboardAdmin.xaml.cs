using HRSystem.Models;
using MySql.Data.MySqlClient;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using BCrypt.Net; // PENTING: Library Hashing

namespace HRSystem.Views
{
    public partial class DashboardAdmin : Window
    {
        private User? _currentUser;
        private const string ConnectionString = "server=localhost;user=root;password=;database=hrsystem";

        // Tarif Lembur per Jam (Bisa diubah)
        private const decimal TARIF_LEMBUR_PER_JAM = 20000;

        private DispatcherTimer? _clockTimer;
        private DispatcherTimer? _dataRefreshTimer;

        public DashboardAdmin(User user)
        {
            InitializeComponent();
            _currentUser = user;

            if (_currentUser != null)
                TxtNamaAdmin.Text = $"Halo, {_currentUser.FullName ?? "Admin"}";

            StartRealtimeSystem();
            RefreshAllData();
            ShowView(ViewDashboard, "Dashboard Overview", BtnMenuDashboard);
        }

        private void StartRealtimeSystem()
        {
            _clockTimer = new DispatcherTimer();
            _clockTimer.Interval = TimeSpan.FromSeconds(1);
            _clockTimer.Tick += (s, e) =>
            {
                if (TxtJam != null) TxtJam.Text = DateTime.Now.ToString("HH:mm:ss");
                if (TxtTanggal != null) TxtTanggal.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
            };
            _clockTimer.Start();

            _dataRefreshTimer = new DispatcherTimer();
            _dataRefreshTimer.Interval = TimeSpan.FromSeconds(5);
            _dataRefreshTimer.Tick += (s, e) =>
            {
                bool isFiltering = TxtSearchLaporan != null && (!string.IsNullOrEmpty(TxtSearchLaporan.Text) || DpStart.SelectedDate.HasValue);
                LoadStats();
                if (!isFiltering) LoadDataAbsensi();
            };
            _dataRefreshTimer.Start();
        }

        private void RefreshAllData()
        {
            LoadStats();
            LoadRecentActivity();
            LoadDataPengajuan();
            LoadDataPegawai();
            LoadDataAbsensi();
        }

        // --- LOAD DATA ---
        private void LoadStats()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    // Statistik Total Pegawai
                    long totalPegawai = Convert.ToInt64(new MySqlCommand("SELECT COUNT(*) FROM users WHERE role='Pegawai'", conn).ExecuteScalar() ?? 0);
                    TxtTotalPegawai.Text = totalPegawai.ToString();

                    // Statistik Pegawai Baru
                    long newHires = 0;
                    try { newHires = Convert.ToInt64(new MySqlCommand("SELECT COUNT(*) FROM users WHERE role='Pegawai' AND MONTH(created_at) = MONTH(NOW()) AND YEAR(created_at) = YEAR(NOW())", conn).ExecuteScalar() ?? 0); } catch { }
                    TxtPegawaiBaru.Text = $"+{newHires} Baru bulan ini";

                    // Statistik Hadir
                    long hadir = Convert.ToInt64(new MySqlCommand("SELECT COUNT(*) FROM absensi WHERE tanggal = CURDATE()", conn).ExecuteScalar() ?? 0);
                    TxtHadir.Text = hadir.ToString();

                    // Persentase
                    double persentase = totalPegawai > 0 ? ((double)hadir / totalPegawai) * 100 : 0;
                    TxtPersentaseHadir.Text = $"{persentase:F1}% dari Total";

                    // Statistik Cuti & Sakit
                    long cuti = Convert.ToInt64(new MySqlCommand("SELECT COUNT(*) FROM pengajuan WHERE status='Approved' AND jenis='Cuti' AND tanggal_mulai = CURDATE()", conn).ExecuteScalar() ?? 0);
                    TxtCuti.Text = cuti.ToString();
                    long sakit = Convert.ToInt64(new MySqlCommand("SELECT COUNT(*) FROM pengajuan WHERE status='Approved' AND jenis='Sakit' AND tanggal_mulai = CURDATE()", conn).ExecuteScalar() ?? 0);
                    TxtSakit.Text = sakit.ToString();

                    // Statistik Alpha
                    long alpha = totalPegawai - hadir - cuti - sakit;
                    if (alpha < 0) alpha = 0;
                    TxtAlpha.Text = alpha.ToString();

                    // Pending Request
                    long pending = Convert.ToInt64(new MySqlCommand("SELECT COUNT(*) FROM pengajuan WHERE status='Pending'", conn).ExecuteScalar() ?? 0);
                    TxtPending.Text = pending.ToString();
                }
            }
            catch { }
        }

        private void LoadRecentActivity()
        {
            var listActivity = new List<dynamic>();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    // Prioritaskan created_at agar jam tidak 00:00
                    string sql = @"SELECT u.full_name, p.jenis, p.status, p.created_at, p.tanggal_mulai 
                                   FROM pengajuan p JOIN users u ON p.user_id = u.id ORDER BY p.id DESC LIMIT 10";
                    using (var cmd = new MySqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string tglStr;
                            try { tglStr = reader.GetDateTime("created_at").ToString("dd MMM HH:mm"); }
                            catch { tglStr = reader.GetDateTime("tanggal_mulai").ToString("dd MMM yyyy"); }

                            listActivity.Add(new
                            {
                                NamaPegawai = reader.GetString("full_name"),
                                Tipe = reader.GetString("jenis"),
                                Status = reader.GetString("status"),
                                Tanggal = tglStr,
                                Keterangan = "Mengajukan " + reader.GetString("jenis")
                            });
                        }
                    }
                }
                if (dgAktivitas != null) dgAktivitas.ItemsSource = listActivity;
            }
            catch { }
        }

        private void LoadDataPengajuan()
        {
            var listData = new List<PengajuanViewModel>();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = @"SELECT p.id, u.full_name, p.jenis, p.tanggal_mulai, p.created_at, p.keterangan, p.status, p.nominal 
                                   FROM pengajuan p JOIN users u ON p.user_id = u.id ORDER BY p.status = 'Pending' DESC, p.created_at DESC";
                    using (var cmd = new MySqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string status = reader.GetString("status");
                            string ket = reader.IsDBNull(reader.GetOrdinal("keterangan")) ? "-" : reader.GetString("keterangan");

                            // Format Nominal (Rp)
                            decimal nom = reader.GetDecimal("nominal");
                            if (nom > 0) ket = $"Rp {nom:N0} | {ket}";

                            string warna = status == "Approved" ? "#4CAF50" : (status == "Rejected" ? "#F44336" : "#FF9800");

                            string tglTampil;
                            try { tglTampil = reader.GetDateTime("created_at").ToString("dd MMM HH:mm"); }
                            catch { tglTampil = reader.GetDateTime("tanggal_mulai").ToString("dd MMM yyyy"); }

                            listData.Add(new PengajuanViewModel
                            {
                                Id = reader.GetInt32("id"),
                                NamaPegawai = reader.GetString("full_name"),
                                Tipe = reader.GetString("jenis"),
                                Tanggal = tglTampil,
                                Keterangan = ket,
                                Status = status,
                                StatusColor = warna,
                                ActionVisibility = (status == "Pending") ? Visibility.Visible : Visibility.Collapsed
                            });
                        }
                    }
                }
                if (dgPengajuan != null) dgPengajuan.ItemsSource = listData;
            }
            catch { }
        }

        private void LoadDataAbsensi(string search = "", DateTime? start = null, DateTime? end = null)
        {
            var listAbsen = new List<dynamic>();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = @"SELECT a.id, u.full_name, a.tanggal, a.waktu_masuk, a.waktu_pulang, a.lokasi_masuk 
                                   FROM absensi a JOIN users u ON a.user_id = u.id WHERE 1=1";

                    if (!string.IsNullOrEmpty(search)) sql += " AND u.full_name LIKE @search";
                    if (start != null) sql += " AND a.tanggal >= @start";
                    if (end != null) sql += " AND a.tanggal <= @end";

                    sql += " ORDER BY a.tanggal DESC, a.waktu_masuk DESC";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrEmpty(search)) cmd.Parameters.AddWithValue("@search", $"%{search}%");
                        if (start != null) cmd.Parameters.AddWithValue("@start", start.Value.ToString("yyyy-MM-dd"));
                        if (end != null) cmd.Parameters.AddWithValue("@end", end.Value.ToString("yyyy-MM-dd"));

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string masuk = "-", pulang = "-";
                                if (reader["waktu_masuk"] != DBNull.Value) masuk = reader.GetTimeSpan("waktu_masuk").ToString(@"hh\:mm");
                                if (reader["waktu_pulang"] != DBNull.Value) pulang = reader.GetTimeSpan("waktu_pulang").ToString(@"hh\:mm");
                                string lokasi = reader["lokasi_masuk"] != DBNull.Value ? reader["lokasi_masuk"].ToString()! : "Unknown";
                                string tgl = Convert.ToDateTime(reader["tanggal"]).ToString("dd MMM yyyy");

                                listAbsen.Add(new { Id = Convert.ToInt32(reader["id"]), NamaPegawai = reader["full_name"].ToString(), Tanggal = tgl, WaktuMasuk = masuk, WaktuKeluar = pulang, Lokasi = lokasi });
                            }
                        }
                    }
                }
                if (dgLaporan != null) dgLaporan.ItemsSource = listAbsen;
            }
            catch { }
        }

        private void LoadDataPegawai()
        {
            var listUsers = new List<User>();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("SELECT * FROM users ORDER BY full_name ASC", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listUsers.Add(new User { Id = reader.GetInt32("id"), Username = reader.GetString("username"), FullName = reader.GetString("full_name"), Role = reader.GetString("role") });
                        }
                    }
                }
                if (dgUsers != null) dgUsers.ItemsSource = listUsers;
            }
            catch { }
        }

        // --- FILTER & EXPORT ---
        private void BtnFilterAbsensi_Click(object sender, RoutedEventArgs e) => LoadDataAbsensi(TxtSearchLaporan.Text, DpStart.SelectedDate, DpEnd.SelectedDate);
        private void BtnResetFilter_Click(object sender, RoutedEventArgs e) { TxtSearchLaporan.Text = ""; DpStart.SelectedDate = null; DpEnd.SelectedDate = null; LoadDataAbsensi(); }

        private void BtnExportAbsensi_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog { Filter = "CSV File (*.csv)|*.csv", FileName = $"Laporan_Absensi_{DateTime.Now:yyyyMMdd}.csv" };
                if (saveFileDialog.ShowDialog() == true)
                {
                    StringBuilder csv = new StringBuilder();
                    csv.AppendLine("ID,Nama Pegawai,Tanggal,Lokasi Masuk,Jam Masuk,Jam Pulang");
                    if (dgLaporan.ItemsSource is IEnumerable<dynamic> list)
                    {
                        foreach (var item in list)
                        {
                            var id = item.GetType().GetProperty("Id")?.GetValue(item, null);
                            var nama = item.GetType().GetProperty("NamaPegawai")?.GetValue(item, null);
                            var tgl = item.GetType().GetProperty("Tanggal")?.GetValue(item, null);
                            var lok = item.GetType().GetProperty("Lokasi")?.GetValue(item, null)?.ToString().Replace(",", " ");
                            var msk = item.GetType().GetProperty("WaktuMasuk")?.GetValue(item, null);
                            var plg = item.GetType().GetProperty("WaktuKeluar")?.GetValue(item, null);
                            csv.AppendLine($"{id},{nama},{tgl},{lok},{msk},{plg}");
                        }
                    }
                    File.WriteAllText(saveFileDialog.FileName, csv.ToString());
                    MessageBox.Show("Export Berhasil!");
                }
            }
            catch (Exception ex) { MessageBox.Show("Gagal Export: " + ex.Message); }
        }

        // --- BUTTON ACTIONS ---

        // UPDATE STATUS & HITUNG UANG LEMBUR OTOMATIS
        private void BtnTerima_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                // Ambil Keterangan dari baris yang diklik
                string keterangan = "";
                string jenis = "";

                // Cari data di Grid untuk ambil detailnya
                if (dgPengajuan.ItemsSource is List<PengajuanViewModel> list)
                {
                    var item = list.Find(x => x.Id == id);
                    if (item != null)
                    {
                        keterangan = item.Keterangan ?? "";
                        jenis = item.Tipe ?? "";
                    }
                }

                decimal nominalTambahan = 0;

                // LOGIKA HITUNG DUIT LEMBUR
                if (jenis == "Lembur")
                {
                    nominalTambahan = HitungUangLembur(keterangan);
                }

                string pesan = $"Setujui pengajuan ini?";
                if (nominalTambahan > 0) pesan += $"\nSistem mendeteksi Lembur.\nKompensasi: Rp {nominalTambahan:N0} akan ditambahkan.";

                if (MessageBox.Show(pesan, "Konfirmasi Approval", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    UpdateStatusKeDB(id, "Approved", nominalTambahan);
                }
            }
        }

        private void BtnTolak_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                if (MessageBox.Show("Tolak pengajuan ini?", "Konfirmasi", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    UpdateStatusKeDB(id, "Rejected", 0);
                }
            }
        }

        // Fungsi Helper: Update Database
        private void UpdateStatusKeDB(int id, string status, decimal nominal)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = "UPDATE pengajuan SET status=@st, nominal=@nom WHERE id=@id";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@st", status);
                        cmd.Parameters.AddWithValue("@nom", nominal); // Simpan Uang Lembur
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                RefreshAllData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        // Fungsi Helper: Hitung Durasi Lembur dari teks "[17:00 - 19:00] Lembur Project"
        private decimal HitungUangLembur(string text)
        {
            try
            {
                // Regex untuk mencari pola jam: 17:00 - 19:00
                var match = Regex.Match(text, @"(\d{2}:\d{2})\s*-\s*(\d{2}:\d{2})");
                if (match.Success)
                {
                    TimeSpan start = TimeSpan.Parse(match.Groups[1].Value);
                    TimeSpan end = TimeSpan.Parse(match.Groups[2].Value);

                    double durasiJam = (end - start).TotalHours;
                    if (durasiJam < 0) durasiJam += 24; // Handle lembur lintas hari (23:00 - 01:00)

                    // Hitung Duit
                    return (decimal)(durasiJam * (double)TARIF_LEMBUR_PER_JAM);
                }
            }
            catch { }
            return 0; // Gagal parsing atau bukan lembur
        }

        private void BtnSimpanUser_Click(object sender, RoutedEventArgs e)
        {
            string nama = TxtRegNama.Text, user = TxtRegUser.Text, pass = TxtRegPass.Password;
            string role = (CmbRegRole.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Pegawai";
            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass)) return;
            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO users (username, password, full_name, role) VALUES (@u, @p, @n, @r)";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", user);

                        // --- UPDATE HASHING: Enkripsi Password Sebelum Simpan ---
                        string passwordHash = BCrypt.Net.BCrypt.HashPassword(pass);
                        cmd.Parameters.AddWithValue("@p", passwordHash);
                        // --------------------------------------------------------

                        cmd.Parameters.AddWithValue("@n", nama);
                        cmd.Parameters.AddWithValue("@r", role);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("User berhasil dibuat!");
                TxtRegNama.Clear(); TxtRegUser.Clear(); TxtRegPass.Clear();
                LoadDataPegawai();
                LoadStats();
            }
            catch (Exception ex) { MessageBox.Show("Gagal: " + ex.Message); }
        }

        private void BtnHapusUser_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                if (MessageBox.Show("Hapus User?", "Warning", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                        {
                            conn.Open();
                            using (var cmd = new MySqlCommand("DELETE FROM users WHERE id=@id", conn))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        LoadDataPegawai();
                        LoadStats();
                    }
                    catch (Exception ex) { MessageBox.Show(ex.Message); }
                }
            }
        }

        private void BtnResetPass_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                var resetWindow = new ResetPasswordWindow(id);
                resetWindow.Owner = this;
                resetWindow.ShowDialog();
            }
        }

        private void BtnLihatFoto_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                    {
                        conn.Open();
                        string sql = "SELECT foto_masuk FROM absensi WHERE id=@id";
                        using (var cmd = new MySqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                            {
                                byte[] foto = (byte[])result;
                                new FotoViewer(foto).ShowDialog();
                            }
                            else MessageBox.Show("Foto tidak ditemukan.");
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        private void MenuDashboard_Click(object sender, RoutedEventArgs e) => ShowView(ViewDashboard, "Overview", BtnMenuDashboard);
        private void MenuApproval_Click(object sender, RoutedEventArgs e) => ShowView(ViewDataPegawai, "Approval", BtnMenuApproval);
        private void MenuBuatAkun_Click(object sender, RoutedEventArgs e) => ShowView(ViewBuatAkun, "Rekrutmen", BtnMenuBuatAkun);
        private void MenuDataPegawai_Click(object sender, RoutedEventArgs e) { ShowView(ViewMasterPegawai, "Database", BtnMenuDataPegawai); LoadDataPegawai(); }
        private void MenuLaporan_Click(object sender, RoutedEventArgs e) => ShowView(ViewLaporan, "Laporan Absensi", BtnMenuLaporan);

        private void ShowView(UIElement view, string title, Button activeBtn)
        {
            ViewDashboard.Visibility = Visibility.Collapsed;
            ViewDataPegawai.Visibility = Visibility.Collapsed;
            ViewBuatAkun.Visibility = Visibility.Collapsed;
            ViewMasterPegawai.Visibility = Visibility.Collapsed;
            ViewLaporan.Visibility = Visibility.Collapsed;
            view.Visibility = Visibility.Visible;
            if (TxtJudulHalaman != null) TxtJudulHalaman.Text = title;
            ResetMenuColors();
            var converter = new BrushConverter();
            var bgBrush = (Brush?)converter.ConvertFrom("#E3F2FD") ?? Brushes.LightBlue;
            activeBtn.Background = bgBrush;
            if (activeBtn.Content is StackPanel sp && sp.Children.Count > 1)
            {
                var fgBrush = (Brush?)converter.ConvertFrom("#1565C0") ?? Brushes.DarkBlue;
                if (sp.Children[0] is MaterialDesignThemes.Wpf.PackIcon icon) icon.Foreground = fgBrush;
                if (sp.Children[1] is TextBlock txt) { txt.Foreground = fgBrush; txt.FontWeight = FontWeights.Bold; }
            }
        }

        private void ResetMenuColors()
        {
            var buttons = new[] { BtnMenuDashboard, BtnMenuApproval, BtnMenuBuatAkun, BtnMenuDataPegawai, BtnMenuLaporan };
            foreach (var btn in buttons)
            {
                btn.Background = Brushes.Transparent;
                if (btn.Content is StackPanel sp && sp.Children.Count > 1)
                {
                    if (sp.Children[0] is MaterialDesignThemes.Wpf.PackIcon icon) icon.Foreground = Brushes.Gray;
                    if (sp.Children[1] is TextBlock txt) { txt.Foreground = Brushes.Gray; txt.FontWeight = FontWeights.Normal; }
                }
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (_clockTimer != null) _clockTimer.Stop();
            if (_dataRefreshTimer != null) _dataRefreshTimer.Stop();
            new MainWindow().Show();
            this.Close();
        }
    }

    public class PengajuanViewModel
    {
        public int Id { get; set; }
        public string? NamaPegawai { get; set; }
        public string? Tipe { get; set; }
        public string? Tanggal { get; set; }
        public string? Keterangan { get; set; }
        public string? Status { get; set; }
        public string? StatusColor { get; set; }
        public Visibility ActionVisibility { get; set; }
    }
}