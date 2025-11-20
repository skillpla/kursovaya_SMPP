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
using System.Windows.Shapes;

namespace kursovaya_SMPP.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditAdminsWindow.xaml
    /// </summary>
    public partial class EditAdminsWindow : Window
    {
        private Admin _selectedAdmin;
        public EditAdminsWindow(Admin selectedAdmin)
        {
            InitializeComponent();
            _selectedAdmin = selectedAdmin;
            loginInput.Text = _selectedAdmin.LoginAdmin;
            passInput.Text = _selectedAdmin.PasswordAdmin;
            firstNameInput.Text = _selectedAdmin.FirstnameAdmin;
            lastNameInput.Text = _selectedAdmin.LastnameAdmin;
            emailInput.Text = _selectedAdmin.EmailAdmin;
        }

        private void editRowU_Click(object sender, RoutedEventArgs e)
        {
            if ((loginInput.Text != "" && passInput.Text != "" && firstNameInput.Text != "" && lastNameInput.Text != "" && emailInput.Text != ""))
            {
                if (loginInput.Text != _selectedAdmin.LoginAdmin)
                {

                    if (!App.db.Admins.Any(x => x.LoginAdmin == loginInput.Text && x.IdAdmin != _selectedAdmin.IdAdmin))
                    {
                        _selectedAdmin.LoginAdmin = loginInput.Text;

                    }
                    else
                    {
                        MessageBox.Show("Такой логин уже существует. Выберите другой.");

                    }
                }
                else if (loginInput.Text == _selectedAdmin.LoginAdmin)
                {
                    MessageBox.Show("Логин не изменён");
                }

                if (emailInput.Text != _selectedAdmin.EmailAdmin)
                {

                    if (!App.db.Admins.Any(x => x.EmailAdmin == emailInput.Text && x.IdAdmin != _selectedAdmin.IdAdmin))
                    {
                        _selectedAdmin.EmailAdmin = emailInput.Text;
                    }
                    else
                    {
                        MessageBox.Show("Такая почта уже существует. Выберите другую!");
                    }
                }
                else if (emailInput.Text == _selectedAdmin.EmailAdmin)
                {
                    MessageBox.Show("Email не изменён");
                }
                _selectedAdmin.IdAdmin = _selectedAdmin.IdAdmin;
                _selectedAdmin.PasswordAdmin = passInput.Text;
                _selectedAdmin.FirstnameAdmin = firstNameInput.Text;
                _selectedAdmin.LastnameAdmin = lastNameInput.Text;
                App.db.Admins.Update(_selectedAdmin);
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
