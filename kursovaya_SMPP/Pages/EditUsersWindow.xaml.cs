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
    /// Логика взаимодействия для EditUsersWindow.xaml
    /// </summary>
    public partial class EditUsersWindow : Window
    {
        private User _selectedUser;
        public EditUsersWindow(User selectedUser)
        {
            InitializeComponent();
            _selectedUser = selectedUser;

            loginInput.Text = _selectedUser.LoginUser;
            passInput.Text = _selectedUser.PasswordUser;
            firstNameInput.Text = _selectedUser.Firstname;
            lastNameInput.Text = _selectedUser.Lastname;
            emailInput.Text = _selectedUser.Email;
        }

        private void editRowU_Click(object sender, RoutedEventArgs e)
        {
            if ((loginInput.Text != "" && passInput.Text != "" && firstNameInput.Text != "" && lastNameInput.Text != "" && emailInput.Text != ""))
            {
                if (loginInput.Text != _selectedUser.LoginUser)
                {

                    if (!App.db.Users.Any(x => x.LoginUser == loginInput.Text && x.IdUser != _selectedUser.IdUser))
                    {
                        _selectedUser.LoginUser = loginInput.Text;

                    }
                    else
                    {
                        MessageBox.Show("Такой логин уже существует. Выберите другой.");
                        
                    }
                }
                else if (loginInput.Text == _selectedUser.LoginUser)
                {
                    MessageBox.Show("Логин не изменён");
                }

                if (emailInput.Text != _selectedUser.Email)
                {

                    if (!App.db.Users.Any(x => x.Email == emailInput.Text && x.IdUser != _selectedUser.IdUser))
                    {
                        _selectedUser.Email = emailInput.Text;
                    }
                    else
                    {
                        MessageBox.Show("Такая почта уже существует. Выберите другую!");
                    }
                }
                else if (emailInput.Text == _selectedUser.Email)
                {
                    MessageBox.Show("Email не изменён");
                }
                _selectedUser.IdUser = _selectedUser.IdUser;
                _selectedUser.PasswordUser = passInput.Text;
                _selectedUser.Firstname = firstNameInput.Text;
                _selectedUser.Lastname = lastNameInput.Text;
                App.db.Users.Update(_selectedUser);
                App.db.SaveChanges();
                this.Close();

            }
            else
            {
                MessageBox.Show("Нужно заполнить все поля!");
            }
        }

        private void backBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
