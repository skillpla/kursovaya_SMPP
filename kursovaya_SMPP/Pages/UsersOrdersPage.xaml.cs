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
    /// Логика взаимодействия для UsersOrdersPage.xaml
    /// </summary>
    public partial class UsersOrdersPage : Page
    {
        public UsersOrdersPage()
        {
            InitializeComponent();
            dg.ItemsSource = App.db.Orders.Select(x => new
            {
                x.IdOrder,
                Пользователь = App.db.Users.FirstOrDefault(p => p.IdUser == x.IdUser).Firstname + " " +
                App.db.Users.FirstOrDefault(p => p.IdUser == x.IdUser).Lastname,
                Адрес = x.UserAdress,
                Товар = App.db.Products.FirstOrDefault(z => z.IdProduct == x.IdProduct).NameProduct,
                Колличество = x.AmountProducts,
                Полученна = x.DateStartOrder,
                Звкрыта = x.DateEndOrder,
                Статус = x.StatusOrder,
                userId = x.IdUser
            }).Where(c=> c.userId == App.CurrentUser.IdUser).ToList();
        }
        

        private void logOut_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }

        private void userOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UsersOrdersPage());
        }

        private void addOrder_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UsersRowsOrdersPage());
        }

        private void statuses_Click(object sender, RoutedEventArgs e)
        {
            dg.ItemsSource = App.db.AdminsStatuses.Select(x => new
            {
                x.IdStatus,
                x.IdAdminStatus,
                x.Status,
                x.LastActivity

            }).ToList();
        }
    }
}
