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
    /// Логика взаимодействия для AddRowsUsersPage.xaml
    /// </summary>
    public partial class AddRowsUsersPage : Page
    {
        public AddRowsUsersPage()
        {
            InitializeComponent();
        }

        private void backBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void addRow_Click(object sender, RoutedEventArgs e)
        {
            if((loginInput.Text != "" && passInput.Text != "" && firstNameInput.Text != "" && lastNameInput.Text != "" && emailInput.Text != ""))
            {
                
                if(App.db.Users.Any(x => x.LoginUser == loginInput.Text))
                {
                    MessageBox.Show("Логин занят другим пользователем");
                }
                else if (App.db.Users.Any(x => x.Email == emailInput.Text))
                {
                    MessageBox.Show("Email занят другим пользователем");
                }
                else if(!emailInput.Text.Contains('@') && (!emailInput.Text.Contains(".com") || !emailInput.Text.Contains(".ru")))
                {
                    MessageBox.Show("Email указан не правильно\n Правильный формат: yourMail@domen.com");
                }
                else if (App.db.Users.Any(x => x.LoginUser != loginInput.Text && x.Email != emailInput.Text))
                {
                    App.db.Users.Add(new User
                    {
                        LoginUser = loginInput.Text,
                        PasswordUser = passInput.Text,
                        Firstname = firstNameInput.Text,
                        Lastname = lastNameInput.Text,
                        Email = emailInput.Text,
                    });
                    App.db.SaveChanges();
                    NavigationService.Navigate(new AdminsTablesPage());

                }
            }
            else
            {
                MessageBox.Show("Нужно заполнить все поля!");
            }
        }
    }
}
