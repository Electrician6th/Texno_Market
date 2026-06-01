using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Texno_Markett.View.Pages;

namespace Texno_Markett
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new TexnoMarketPage());
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {

        }


        private void LoginMi_Click(object sender, RoutedEventArgs e)
        {
            LogWindow logWindow = new LogWindow();
            if (logWindow.ShowDialog() == true)
            {
                EquipmentMi.Visibility = Visibility.Visible;
                LogoutMi.Visibility = Visibility.Visible;
                LoginMi.Visibility = Visibility.Collapsed;
            }

        }

        private void EquipmentMi_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new EquipmentPage());
        }

        private void Techinique_Click(object sender, RoutedEventArgs e)
        {

        }

        private void CloseAppMi_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void LogoutMi_Click(object sender, RoutedEventArgs e)
        {

        }
    }
    }