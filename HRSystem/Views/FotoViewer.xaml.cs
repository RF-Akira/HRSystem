using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace HRSystem.Views
{
    public partial class FotoViewer : Window
    {
        public FotoViewer(byte[] fotoBytes)
        {
            InitializeComponent();
            LoadImage(fotoBytes);
        }

        private void LoadImage(byte[] fotoBytes)
        {
            if (fotoBytes == null || fotoBytes.Length == 0)
            {
                TxtInfo.Visibility = Visibility.Visible;
                return;
            }

            try
            {
                using (var ms = new MemoryStream(fotoBytes))
                {
                    var image = new BitmapImage();
                    image.BeginInit();
                    image.CacheOption = BitmapCacheOption.OnLoad;
                    image.StreamSource = ms;
                    image.EndInit();
                    ImgBukti.Source = image;
                }
            }
            catch
            {
                TxtInfo.Text = "Gagal memuat gambar (Error Format)";
                TxtInfo.Visibility = Visibility.Visible;
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}