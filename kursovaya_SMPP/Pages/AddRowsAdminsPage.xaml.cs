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
    /// Логика взаимодействия для AddRowsAdminsPage.xaml
    /// </summary>
    public partial class AddRowsAdminsPage : Page
    {
        public AddRowsAdminsPage()
        {
            InitializeComponent();
        }

        private void addRow_Click(object sender, RoutedEventArgs e)
        {
            if ((loginInput.Text != "" && passInput.Text != "" && firstNameInput.Text != "" && lastNameInput.Text != "" && emailInput.Text != ""))
            {

                if (App.db.Admins.Any(x => x.LoginAdmin == loginInput.Text))
                {
                    MessageBox.Show("Логин занят другим пользователем");
                }
                else if (App.db.Admins.Any(x => x.EmailAdmin == emailInput.Text))
                {
                    MessageBox.Show("Email занят другим пользователем");
                }
                else if (!emailInput.Text.Contains('@') && (!emailInput.Text.Contains(".com") || !emailInput.Text.Contains(".ru")))
                {
                    MessageBox.Show("Email указан не правильно\n Правильный формат: yourMail@domen.com");
                }
                else if (App.db.Admins.Any(x => x.LoginAdmin != loginInput.Text && x.EmailAdmin != emailInput.Text))
                {
                    App.db.Admins.Add(new Admin
                    {
                        LoginAdmin = loginInput.Text,
                        PasswordAdmin = passInput.Text,
                        FirstnameAdmin = firstNameInput.Text,
                        LastnameAdmin = lastNameInput.Text,
                        EmailAdmin = emailInput.Text,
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

        private void backBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void addRow_Click_1(object sender, RoutedEventArgs e)
        {

        }
    }
}
