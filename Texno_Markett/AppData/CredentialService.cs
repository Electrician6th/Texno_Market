using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Texno_Markett.Models;

namespace Texno_Markett.AppData
{
    public static class CredentialService
    {
        private const string KeyCurrentAdministrator = "Administrator";

        public static User? Administrator
        {
            get => Application.Current.Properties[KeyCurrentAdministrator] as User;

            set => Application.Current.Properties[KeyCurrentAdministrator] = value;
        }

        public static bool HasAdministrator => Administrator != null;
        
        public static void ClearAdministrator() =>
            Application.Current.Properties.Remove(KeyCurrentAdministrator);

        public static string? SaveLogin
        {
            get => Properties.Settings.Default.SaveLogin;

            set => Properties.Settings.Default.SaveLogin = value;
        }

        public static string? SavePassword
        {
            get => Properties.Settings.Default.SavePassword;
            set => Properties.Settings.Default.SavePassword = value;

        }

        public static bool AutoLogin
        {
            get => Properties.Settings.Default.AutoLogin;
            set => Properties.Settings.Default.AutoLogin=value;
        }

        public static void SaveCredentials (string login, string password)
        {
            SaveLogin = login;
            SavePassword = password;
            AutoLogin = true;
            Properties.Settings.Default.Save();
        }
        public static void ClearCredentials()
        {
            SaveLogin=string.Empty;
            SavePassword=string.Empty;
            AutoLogin = false;
            Properties.Settings.Default.Save();
        }
    }
}
