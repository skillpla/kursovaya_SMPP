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
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {

        public LoginPage()
        {
            InitializeComponent();
        }

        private void checkPass_Click(object sender, RoutedEventArgs e)
        {
            if (checkPass.IsChecked == true)
            {
                hiddenPass.Text = passInput.Password;
                passInput.Visibility = Visibility.Collapsed;
                hiddenPass.Visibility = Visibility.Visible;
            }
            else
            {
                passInput.Password = hiddenPass.Text;
                hiddenPass.Visibility = Visibility.Collapsed;
                passInput.Visibility = Visibility.Visible;
            }
        }

        private void aboutProgram_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AboutPage());
        }

        private void loginButton_Click(object sender, RoutedEventArgs e)
        {
            string password = "";
            if(checkPass.IsChecked == true)
            {
                password = hiddenPass.Text.Trim();
            }
            else
            {
                password = passInput.Password.Trim();
            }

            if (App.db.Users.Any(x => x.LoginUser == loginInput.Text && x.PasswordUser == password))
            {
                var user = App.db.Users.FirstOrDefault(x => x.LoginUser == loginInput.Text && x.PasswordUser == password);
                App.CurrentUser = user;
                NavigationService.Navigate(new UsersPage());
            }
            else if(App.db.Admins.Any(x => x.LoginAdmin == loginInput.Text && x.PasswordAdmin == password))
            {
                var admin = App.db.Admins.FirstOrDefault(x => x.LoginAdmin == loginInput.Text && x.PasswordAdmin == password);
                App.CurrentAdmin = admin;
                var existingStatus = App.db.AdminsStatuses.FirstOrDefault(x => x.IdAdminStatus == admin.IdAdmin);
                existingStatus.Status = "В сети";
                App.db.SaveChanges();
                NavigationService.Navigate(new AdminsPage());
            }
            else
            {
                MessageBox.Show("что-то не правильно");
                passInput.Password = "";
                hiddenPass.Text = "";
            }

        }
    }
}
