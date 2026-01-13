using HRSystem.Models;
using MySql.Data.MySqlClient;
using Newtonsoft.Json.Linq;
using OpenCvSharp;
using OpenCvSharp.WpfExtensions;
using System.Net.Http;
using System.Windows;
using System.Windows.Threading;

// Alias Penting: Mengatasi Error Ambiguous Reference 'Window'

namespace HRSystem.Views
{
    public partial class DashboardPegawai : System.Windows.Window
    {
        private User? _userLogin;

        // --- Variabel Kamera ---
        private VideoCapture? _capture;
        private Mat? _frame;
        private Thread? _cameraThread;
        private volatile bool _isCameraRunning = false;

        // --- Konfigurasi Database ---
        private const string ConnectionString = "server=localhost;user=root;password=;database=hrsystem";

        public DashboardPegawai(User user)
        {
            InitializeComponent();
            _userLogin = user;

            SetupUserInfo();
            StartClock();
            GetLocation();
        }

        private void SetupUserInfo()
        {
            if (_userLogin != null)
            {
                string namaLengkap = _userLogin.FullName ?? "Pegawai";

                if (txtNamaSapaan != null) txtNamaSapaan.Text = $"Halo, {namaLengkap}!";
                if (txtNamaBawah != null) txtNamaBawah.Text = namaLengkap;

                if (txtInisial != null)
                {
                    string inisial = "US";
                    if (!string.IsNullOrEmpty(namaLengkap))
                    {
                        var parts = namaLengkap.Trim().Split(' ');
                        if (parts.Length >= 2)
                        {
                            char first = parts[0].FirstOrDefault();
                            char second = parts[1].FirstOrDefault();
                            inisial = $"{first}{second}".ToUpper();
                        }
                        else if (namaLengkap.Length > 0)
                        {
                            inisial = namaLengkap.Substring(0, 1).ToUpper();
                        }
                    }
                    txtInisial.Text = inisial;
                }
            }
        }

        // --- 1. JAM DIGITAL ---
        private void StartClock()
        {
            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) =>
            {
                if (TxtJam != null) TxtJam.Text = DateTime.Now.ToString("HH:mm:ss");
                if (TxtTanggal != null) TxtTanggal.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
            };
            timer.Start();
        }

        // --- 2. LOKASI SPESIFIK ---
        private async void GetLocation()
        {
            try
            {
                if (TxtLokasi != null) TxtLokasi.Text = "Mencari Koordinat...";

                using (HttpClient client = new HttpClient())
                {
                    // Menggunakan API publik untuk mendapatkan lokasi berdasarkan IP
                    client.Timeout = TimeSpan.FromSeconds(5);
                    string json = await client.GetStringAsync("http://ip-api.com/json/");
                    JObject data = JObject.Parse(json);

                    string kota = data["city"]?.ToString() ?? "Unknown";
                    string provinsi = data["regionName"]?.ToString() ?? "";
                    string negara = data["country"]?.ToString() ?? "Unknown";
                    string lat = data["lat"]?.ToString() ?? "0";
                    string lon = data["lon"]?.ToString() ?? "0";
                    string ip = data["query"]?.ToString() ?? "-";

                    if (TxtLokasi != null)
                    {
                        TxtLokasi.Text = $"{kota}, {provinsi}";
                        TxtLokasi.Tag = $"IP: {ip} | {kota}, {provinsi}, {negara} | Lat: {lat}, Lon: {lon}";
                    }
                }
            }
            catch
            {
                if (TxtLokasi != null) TxtLokasi.Text = "Lokasi Offline";
            }
        }

        // --- 3. FITUR KAMERA (OPENCV) ---
        private void BtnStartCamera_Click(object sender, RoutedEventArgs e)
        {
            if (_isCameraRunning) return;

            try
            {
                _capture = new VideoCapture(0);

                if (_capture.IsOpened())
                {
                    _isCameraRunning = true;
                    _frame = new Mat();

                    _cameraThread = new Thread(CameraLoop);
                    _cameraThread.IsBackground = true;
                    _cameraThread.Start();

                    if (PanelPlaceholder != null) PanelPlaceholder.Visibility = Visibility.Collapsed;
                }
                else
                {
                    MessageBox.Show("Tidak dapat membuka kamera. Pastikan kamera terpasang.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal menyalakan kamera: {ex.Message}");
            }
        }

        private void CameraLoop()
        {
            while (_isCameraRunning && _capture != null && !_capture.IsDisposed)
            {
                try
                {
                    if (_frame == null) _frame = new Mat();
                    _capture.Read(_frame);

                    if (!_frame.Empty())
                    {
                        // Update UI dari Thread yang berbeda wajib pakai Dispatcher
                        Dispatcher.Invoke(() =>
                        {
                            if (imgCameraPreview != null)
                                imgCameraPreview.Source = _frame.ToBitmapSource();
                        });
                    }
                }
                catch { }
                Thread.Sleep(30); // Delay sedikit agar CPU tidak 100%
            }
        }

        private void StopCamera()
        {
            _isCameraRunning = false;
            if (_cameraThread != null && _cameraThread.IsAlive) _cameraThread.Join(500);

            if (_capture != null)
            {
                _capture.Release();
                _capture.Dispose();
                _capture = null;
            }
        }

        // --- 4. LOGIKA DATABASE (MYSQL) - ABSENSI ---

        private void SimpanAbsenMasukDB(byte[] foto, string lokasi)
        {
            if (_userLogin == null) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();

                    // 1. Cek apakah sudah absen hari ini
                    string cekSql = "SELECT COUNT(*) FROM absensi WHERE user_id=@uid AND tanggal=@tgl";
                    using (MySqlCommand cmdCek = new MySqlCommand(cekSql, conn))
                    {
                        cmdCek.Parameters.AddWithValue("@uid", _userLogin.Id);
                        cmdCek.Parameters.AddWithValue("@tgl", DateTime.Now.ToString("yyyy-MM-dd"));
                        int count = Convert.ToInt32(cmdCek.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("Anda sudah melakukan Absen Masuk hari ini!", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }
                    }

                    // 2. Insert Data Absen Masuk
                    string sql = "INSERT INTO absensi (user_id, tanggal, waktu_masuk, lokasi_masuk, foto_masuk) VALUES (@uid, @tgl, @jam, @loc, @foto)";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", _userLogin.Id);
                        cmd.Parameters.AddWithValue("@tgl", DateTime.Now.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@jam", DateTime.Now.ToString("HH:mm:ss"));
                        cmd.Parameters.AddWithValue("@loc", lokasi);
                        cmd.Parameters.AddWithValue("@foto", foto);
                        cmd.ExecuteNonQuery();
                    }
                }

                string pesan = $"ABSEN MASUK BERHASIL!\n\nWaktu: {DateTime.Now:HH:mm:ss}\nLokasi: {lokasi}";
                MessageBox.Show(pesan, "Sukses", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan ke database: " + ex.Message, "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SimpanAbsenPulangDB(byte[] foto, string lokasi)
        {
            if (_userLogin == null) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();

                    // Update data absen hari ini dengan waktu pulang
                    string sql = "UPDATE absensi SET waktu_pulang=@jam, lokasi_pulang=@loc, foto_pulang=@foto WHERE user_id=@uid AND tanggal=@tgl";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@jam", DateTime.Now.ToString("HH:mm:ss"));
                        cmd.Parameters.AddWithValue("@loc", lokasi);
                        cmd.Parameters.AddWithValue("@foto", foto);
                        cmd.Parameters.AddWithValue("@uid", _userLogin.Id);
                        cmd.Parameters.AddWithValue("@tgl", DateTime.Now.ToString("yyyy-MM-dd"));

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            string pesan = $"ABSEN PULANG BERHASIL!\n\nWaktu: {DateTime.Now:HH:mm:ss}\nLokasi: {lokasi}\nHati-hati di jalan!";
                            MessageBox.Show(pesan, "Sampai Jumpa", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            MessageBox.Show("Gagal Absen Pulang.\nAnda belum melakukan Absen Masuk hari ini.", "Peringatan", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal update database: " + ex.Message, "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // --- 5. EVENT HANDLER TOMBOL ABSEN ---

        private bool IsCameraReady()
        {
            if (!_isCameraRunning || _frame == null || _frame.Empty())
            {
                MessageBox.Show("Nyalakan kamera terlebih dahulu!", "Peringatan", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        private string GetLocationData()
        {
            return TxtLokasi?.Tag?.ToString() ?? TxtLokasi?.Text ?? "Unknown Location";
        }

        private void FinalizeAttendance()
        {
            StopCamera();
            if (PanelPlaceholder != null) PanelPlaceholder.Visibility = Visibility.Visible;
            if (imgCameraPreview != null) imgCameraPreview.Source = null;
        }

        // A. ABSEN MASUK
        private void BtnAbsenMasuk_Click(object sender, RoutedEventArgs e)
        {
            if (!IsCameraReady()) return;

            if (_userLogin != null && _frame != null)
            {
                bool success = Cv2.ImEncode(".jpg", _frame, out byte[] fotoBytes);

                if (success)
                {
                    SimpanAbsenMasukDB(fotoBytes, GetLocationData());
                    FinalizeAttendance();
                }
                else
                {
                    MessageBox.Show("Gagal mengambil gambar dari kamera.");
                }
            }
        }

        // B. ABSEN PULANG
        private void BtnAbsenPulang_Click(object sender, RoutedEventArgs e)
        {
            if (!IsCameraReady()) return;

            if (_userLogin != null && _frame != null)
            {
                bool success = Cv2.ImEncode(".jpg", _frame, out byte[] fotoBytes);

                if (success)
                {
                    SimpanAbsenPulangDB(fotoBytes, GetLocationData());
                    FinalizeAttendance();
                }
                else
                {
                    MessageBox.Show("Gagal mengambil gambar dari kamera.");
                }
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            StopCamera();
            base.OnClosed(e);
        }

        // --- 6. NAVIGASI MENU (YANG DIPERBAIKI) ---
        // Kita menghapus fungsi 'OpenWindow' dan memanggil Window secara langsung
        // agar tidak terkena error "Window must be the root of the tree".

        private void BukaCuti(object sender, RoutedEventArgs e)
        {
            if (_userLogin != null) new CutiView(_userLogin).Show();
        }

        private void BukaReimbursement(object sender, RoutedEventArgs e)
        {
            if (_userLogin != null) new ReimbursementView(_userLogin).Show();
        }

        private void BukaLembur(object sender, RoutedEventArgs e)
        {
            if (_userLogin != null) new LemburView(_userLogin).Show();
        }

        private void BukaKasbon(object sender, RoutedEventArgs e)
        {
            if (_userLogin != null) new KasbonView(_userLogin).Show();
        }

        private void BukaResign(object sender, RoutedEventArgs e)
        {
            if (_userLogin != null) new ResignView(_userLogin).Show();
        }

        private void BukaProfil(object sender, RoutedEventArgs e)
        {
            if (_userLogin != null) new ProfilView(_userLogin).ShowDialog();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            StopCamera();
            new MainWindow().Show();
            this.Close();
        }
    }
}