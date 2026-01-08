using HRSystem.Models;
using System.Windows;
using System.Windows.Controls;

namespace HRSystem.Views
{
    public partial class DashboardPegawai : Window
    {
        private User? _userLogin;

        public DashboardPegawai()
        {
            InitializeComponent();
            NavigateToHome();
        }

        public DashboardPegawai(User user)
        {
            InitializeComponent();
            _userLogin = user;
            NavigateToHome();
        }

        private void NavigateToHome()
        {
            var home = new DashboardHome();
            if (_userLogin != null) home.SetUser(_userLogin);
            MainContent.Content = home;
        }

        // ==========================================
        // SINGLE PAGE NAVIGATION (SPA)
        // ==========================================
        private void BukaDashboard(object sender, RoutedEventArgs e)
        {
            NavigateToHome();
        }

        private void BukaCuti(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new CutiView();
        }

        private void BukaLembur(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new LemburView();
        }

        private void BukaKasbon(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new KasbonView();
        }

        private void BukaReimbursement(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new ReimbursementView();
        }

        private void BukaResign(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new ResignView();
        }

        // LOGOUT
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }
    }
}