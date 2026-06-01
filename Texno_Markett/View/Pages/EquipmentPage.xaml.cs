using Castle.Core.Resource;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Texno_Markett.Models;
using Texno_Markett.View.Windows;
using static Azure.Core.HttpHeader;

namespace Texno_Markett.View.Pages
{
    /// <summary>
    /// Логика взаимодействия для EquipmentPage.xaml
    /// </summary>
    public partial class EquipmentPage : Page
    {

        private List<Equipment> _equipment;
        private Equipment _selectedEquipment;
        public EquipmentPage()
        {
            InitializeComponent();

            _equipment= App.GetContext().Equipment.ToList();
        }

        private void LoadData(List<Equipment> equipmentlist)
        {
            EquipmentLv.ItemsSource = equipmentlist;
        }

       
        private void SearchBtn_Click(object sender, RoutedEventArgs e)
        {
            EquipmentLv.Visibility = Visibility.Visible;
           
            string InventoruNumber = NumberTb.Text;
            string Name = NameTb.Text;

            if (string.IsNullOrWhiteSpace(InventoruNumber) && string.IsNullOrWhiteSpace(Name))
            {
                LoadData(_equipment);
            }
            else
            {
                List<Equipment> filterEquipment = _equipment.Where(equipment => equipment.InventoryNumber.Contains(InventoruNumber, StringComparison.OrdinalIgnoreCase) &&
                equipment.Name.Contains(Name, StringComparison.OrdinalIgnoreCase)).ToList();

                LoadData(filterEquipment);
            }
                
   
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            ManageCustomerWindow manageCustomerWindow = new ManageCustomerWindow();
            {
                EquipmentLv.ItemsSource= _equipment=App.GetContext().Equipment.ToList();

                {
                    EquipmentLv.ItemsSource=_equipment=App.GetContext().Equipment.ToList();
                }
            }
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            ManageCustomerWindow manualCustomerWindow = new ManageCustomerWindow();

            
        }
    }
}
