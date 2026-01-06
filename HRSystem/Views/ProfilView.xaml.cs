using HRSystem.Models;
using System.Windows;

namespace HRSystem.Views
{
    public partial class ProfilView : Window
    {
        public ProfilView(User user)
        {
            InitializeComponent();
            LoadUserData(user);
        }

        private void LoadUserData(User user)
        {
            if (user != null)
            {
                TxtNama.Text = user.FullName ?? "Tanpa Nama";
                TxtRole.Text = user.Role ?? "Pegawai";
                TxtUserId.Text = user.Id.ToString("D4"); // Format 0001
                TxtUsername.Text = user.Username;
            }
        }

        private void BtnTutup_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}