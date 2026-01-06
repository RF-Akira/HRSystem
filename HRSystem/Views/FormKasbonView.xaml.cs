using HRSystem.Data;
using HRSystem.Models;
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

        public FormKasbonView(User user)
        {
            InitializeComponent();
            _currentUser = user;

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
            // PERBAIKAN: Cek null dengan aman menggunakan pola "is"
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
            if (string.IsNullOrWhiteSpace(TxtNominal.Text) ||
                CmbTenor.SelectedItem == null ||
                string.IsNullOrWhiteSpace(TxtKeperluan.Text))
            {
                MessageBox.Show("Mohon lengkapi data pengajuan.", "Peringatan");
                return;
            }

            // PERBAIKAN: Safe casting untuk menghindari warning CS8600/CS8602
            if (CmbTenor.SelectedItem is not ComboBoxItem selectedItem || selectedItem.Content == null)
            {
                MessageBox.Show("Pilih tenor yang valid.", "Error");
                return;
            }

            long nominal = long.Parse(TxtNominal.Text);
            string tenor = selectedItem.Content.ToString() ?? "1 Bulan";

            int bulan = int.Parse(tenor.Split(' ')[0]);
            long cicilan = nominal / bulan;

            string strNominal = "Rp " + nominal.ToString("N0");
            string strCicilan = "Rp " + cicilan.ToString("N0");
            string keperluan = TxtKeperluan.Text;

            string dataGabungan = $"{strNominal}|{tenor}|{strCicilan}|{keperluan}";

            string nama = _currentUser.FullName ?? "Pegawai";
            string tgl = DateTime.Now.ToString("dd MMM yyyy");

            bool sukses = DatabaseHelper.AddPengajuan(_currentUser.Id, nama, "Kasbon", dataGabungan, tgl);

            if (sukses)
            {
                MessageBox.Show("Pengajuan Kasbon Berhasil!", "Sukses", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("Gagal menyimpan ke database.", "Error");
            }
        }

        private void BtnBatal_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}