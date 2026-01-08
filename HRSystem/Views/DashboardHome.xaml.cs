using System.Windows.Controls;
using HRSystem.Models;

namespace HRSystem.Views
{
    public partial class DashboardHome : UserControl
    {
        public DashboardHome()
        {
            InitializeComponent();
        }

        // Optional: Method to set user data if needed
        public void SetUser(User user)
        {
            if (user != null)
            {
                txtNamaSapaan.Text = $"Halo, {user.FullName}!";
            }
        }
    }
}