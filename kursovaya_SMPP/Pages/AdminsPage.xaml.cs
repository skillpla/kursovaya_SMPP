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
    /// Логика взаимодействия для AdminsPage.xaml
    /// </summary>
    public partial class AdminsPage : Page
    {
        public AdminsPage()
        {
            InitializeComponent();
            var admin = App.CurrentAdmin;
            titleAdmin.Text = admin.FirstnameAdmin + "!";
        }


        private void adminsTables_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AdminsTablesPage());
        }

        private void adminsOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AdminOredersPage());
        }

        private void logOut_Click(object sender, RoutedEventArgs e)
        {
            var admin = App.CurrentAdmin;
            var existingStatus = App.db.AdminsStatuses.FirstOrDefault(x => x.IdAdminStatus == admin.IdAdmin);
            existingStatus.Status = "Оффлайн";
            existingStatus.LastActivity = DateTime.Now;
            App.db.SaveChanges();
            NavigationService.Navigate(new LoginPage());
        }

        private void historyOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AdminOredersPage());
        }

        private void result_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ResultPage());
        }
    }
}
