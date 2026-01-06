using HRSystem.Data;
using HRSystem.Models;
using System;
using System.Windows;

namespace HRSystem.Views
{
    public partial class ResignView : Window
    {
        private User _currentUser;

        // Constructor wajib terima User
        public ResignView(User user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        private void BtnKirim_Click(object sender, RoutedEventArgs e)
        {
            if (DpTanggalTerakhir.SelectedDate == null || CmbAlasan.SelectedItem == null || string.IsNullOrWhiteSpace(TxtDetail.Text))
            {
                MessageBox.Show("Lengkapi semua data.", "Warning");
                return;
            }

            string nama = _currentUser.FullName ?? "Pegawai";
            string tgl = DpTanggalTerakhir.SelectedDate.Value.ToString("dd MMM yyyy");
            string ket = $"Alasan: {CmbAlasan.Text} | {TxtDetail.Text}";

            bool sukses = DatabaseHelper.AddPengajuan(_currentUser.Id, nama, "Resign", ket, tgl);

            if (sukses)
            {
                MessageBox.Show("Resign Berhasil Diajukan.", "Sukses");
                this.Close();
            }
        }

        private void BtnBatal_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}