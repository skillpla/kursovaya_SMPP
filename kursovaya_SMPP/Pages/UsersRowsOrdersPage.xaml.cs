using kursovaya_SMPP.Models;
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

namespace kursovaya_SMPP.Pages
{
    /// <summary>
    /// Логика взаимодействия для UsersRowsOrdersPage.xaml
    /// </summary>
    public partial class UsersRowsOrdersPage : Page
    {
        public UsersRowsOrdersPage()
        {
            InitializeComponent();
            var productNames = App.db.Products.Select(p => p.NameProduct).ToList();
            productInput.ItemsSource = productNames;
            productInput.Items.Refresh();
            
        }

        private void backBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UsersOrdersPage());
        }

        private void addRow_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                if (adressInput.Text != null && productInput.Text != null & amountInput.Text != null)
                {
                    if (Convert.ToInt32(amountInput.Text) <= 0)
                    {
                        MessageBox.Show("В 'Кол-во' нужно ввести цифру больше чем 0");
                    }
                    else
                    {
                        App.db.Orders.Add(new Order
                        {
                            DateStartOrder = DateOnly.FromDateTime(DateTime.Now),
                            UserAdress = adressInput.Text,
                            IdProduct = App.db.Products.FirstOrDefault(x => x.NameProduct == productInput.Text).IdProduct,
                            AmountProducts = Convert.ToInt32(amountInput.Text),
                            StatusOrder = "Открыта",
                            IdUser = App.CurrentUser.IdUser,
                        });
                        App.db.SaveChanges();
                        NavigationService.Navigate(new UsersOrdersPage());
                    }
                }
                else
                {
                    MessageBox.Show("Необходимо заполнить все поля");
                }
            }
            catch (Exception)
            {

                MessageBox.Show("Необходимо заполнить все поля");
            }
        }
    }
}
