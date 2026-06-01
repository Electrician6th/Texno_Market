using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Texno_Markett.AppData;
using Texno_Markett.Models;

namespace Texno_Markett
{
    /// <summary>
    /// Логика взаимодействия для LogWindow.xaml
    /// </summary>
    public partial class LogWindow : Window
    {
        public LogWindow()
        {
            InitializeComponent();
        }

        private void AutorezationBtn_Click(object sender, RoutedEventArgs e)
        {
            if (Validate())
            {
                User administrator = App.GetContext().Users.FirstOrDefault(administrator =>
                administrator.Login == LoginTb.Text && administrator.Password == PasswordPb.Password);

                if (administrator != null)
                {
                    if (RememberCmb.IsChecked == true) CredentialService.SaveCredentials(LoginTb.Text, PasswordPb.Password);

                    Feedback.Information("Успешная авторизация.");

                    MainWindow window = new MainWindow();
                    window.Show();

                    Close();
                }
                else
                {
                    Feedback.Error("Пользователь не найден.");
                }
                
                CredentialService.Administrator=administrator;
            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(LoginTb.Text))
            {
                Feedback.Warning("Введите логин.");
                LoginTb.Focus();
                return false;
            }    
            if (string.IsNullOrWhiteSpace(PasswordPb.Password))
            {
                Feedback.Warning("Введите пароль.");
                PasswordPb.Focus();
                return false;
            }
            return true;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            if (CredentialService.AutoLogin && !string.IsNullOrWhiteSpace(CredentialService.SaveLogin))
            {
                LoginTb.Text=CredentialService.SaveLogin;
                PasswordPb.Password=CredentialService.SavePassword;
                RememberCmb.IsChecked=CredentialService.AutoLogin;
            }

        }
    }
}
