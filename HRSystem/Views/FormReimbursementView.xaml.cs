using HRSystem.Data;
using HRSystem.Models;
using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace HRSystem.Views
{
    public partial class FormReimbursementView : Window
    {
        private User _currentUser;

        public FormReimbursementView(User user)
        {
            InitializeComponent();
            _currentUser = user;
            DpTanggal.SelectedDate = DateTime.Today; // Default hari ini
        }

        // Validasi hanya angka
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

            // 2. Ambil Data
            if (CmbKategori.SelectedItem is not ComboBoxItem selectedKategori || selectedKategori.Content == null)
            {
                return; // Safety check
            }

            long nominal = long.Parse(TxtNominal.Text);
            string strNominal = "Rp " + nominal.ToString("N0");
            string kategori = selectedKategori.Content.ToString() ?? "-";
            string keterangan = TxtKeterangan.Text;

            // 3. Format Simpan: "NOMINAL|KATEGORI|KETERANGAN"
            string dataGabungan = $"{strNominal}|{kategori}|{keterangan}";

            string nama = _currentUser.FullName ?? "Pegawai";
            string tglTransaksi = DpTanggal.SelectedDate.Value.ToString("dd MMM yyyy");

            // 4. Simpan ke Database
            bool sukses = DatabaseHelper.AddPengajuan(_currentUser.Id, nama, "Reimbursement", dataGabungan, tglTransaksi);

            if (sukses)
            {
                MessageBox.Show("Klaim Reimbursement berhasil diajukan!", "Sukses", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("Gagal menyimpan data.", "Error");
            }
        }

        private void BtnBatal_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}