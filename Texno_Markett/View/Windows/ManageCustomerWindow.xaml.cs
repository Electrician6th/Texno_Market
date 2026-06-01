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

namespace Texno_Markett.View.Windows
{
    /// <summary>
    /// Логика взаимодействия для ManageCustomerWindow.xaml
    /// </summary>
    public partial class ManageCustomerWindow : Window
    {
        private List<Equipment> _equipment;
     
        public ManageCustomerWindow()
        {
            InitializeComponent();
            _equipment = App.GetContext().Equipment.ToList();

            Load();
            Title = "Добавить оборудование";
            Visibility = Visibility.Visible;
            EditBtn.Visibility = Visibility.Collapsed;
            InventoryNumberTb.Text = GenerateNumber();
            
        }

        public ManageCustomerWindow(Equipment selectedEquipment)
        {
            InitializeComponent();
            _equipment = App.GetContext().Equipment.ToList();
            Title = "Редактировать оборудование";
            AddBtn.Visibility = Visibility.Collapsed;
            EditBtn.Visibility= Visibility.Visible;
            InventoryNumberTb.Text = selectedEquipment.InventoryNumber;

            

            Load();
            Title = "Редактировать оборудование";
            InventoryNumberTb.Text = selectedEquipment.InventoryNumber;

            DataContext = selectedEquipment;
        }

        private void AddEquipment()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(InventoryNumberTb.Text) ||
                        string.IsNullOrWhiteSpace(NameTb.Text))
                {
                    Feedback.Warning("Заполните все поля!");
                    
                }
                else
                {
                    
                    Equipment newEquipment = new Equipment()
                    {
                        InventoryNumber = InventoryNumberTb.Text,
                        Name = NameTb.Text,
                        CategoryId = (int)CategoryCmb.SelectedValue,
                        StatusId = (int)StatusCmb.SelectedValue,
                        //PurchaseDate = PurchaseDateDp.SelectedDate.Value,
                        LocationId = (int)LocationCmb.SelectedValue,
                        ResponsibleId = (int)ResponsibleCmb.SelectedValue
                    };
                    App.GetContext().Equipment.Add(newEquipment);
                

                    App.GetContext().SaveChanges();
                    Feedback.Information("Оборудование добавлено");
                    DialogResult = true;
                }
            }
            catch (Exception exception)
            {
                Feedback.Error(exception);
            }
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            AddEquipment();
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Load()
        {
            CategoryCmb.ItemsSource = _equipment;
            StatusCmb.ItemsSource = _equipment;
            LocationCmb.ItemsSource = _equipment;
            ResponsibleCmb.ItemsSource = _equipment;
        }
        private string GenerateNumber()
        {
            int lastnumber = Convert.ToInt32(App.GetContext().Equipment.Max(x => x.InventoryNumber).Substring(1));
            //=> "C1015" => "1015"=>1015

            ++lastnumber;// =>1015 +1 +>1016
            return $"C{lastnumber}";//"C1016"

        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
