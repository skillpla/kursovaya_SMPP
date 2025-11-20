using kursovaya_SMPP.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System;
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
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
using System.Security.Cryptography;

namespace kursovaya_SMPP.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdminsTablesPage.xaml
    /// </summary>
    public partial class AdminsTablesPage : Page
    {
        private string currentTable;

        public AdminsTablesPage()
        {
            InitializeComponent();
            dg.ItemsSource = App.db.Users.Select(x => new
            {
                x.IdUser,
                Логин = x.LoginUser,
                Пароль = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(x.PasswordUser))),
                Имя = x.Firstname,
                Фамилия = x.Lastname,
                x.Email,
            }).ToList();
            addRow.Visibility = Visibility.Visible;
            editRow.Visibility = Visibility.Visible;
            firstNameSearch.Visibility = Visibility.Visible;
            lastNameSearch.Visibility = Visibility.Visible;
            loginSearch.Visibility = Visibility.Visible;
            emailSearch.Visibility = Visibility.Visible;
            nameProductSearch.Visibility = Visibility.Collapsed;
            idProductSearch.Visibility = Visibility.Collapsed;
            adressSearch.Visibility = Visibility.Collapsed;
            currentTable = "Users";
        }


        private void tableUsers_Click(object sender, RoutedEventArgs e)
        {
            addRow.Visibility = Visibility.Visible;
            editRow.Visibility = Visibility.Visible;
            searchCombobox.Text = "";
            dg.ItemsSource = App.db.Users.Select(x => new
            {
                x.IdUser,
                Логин = x.LoginUser,
                Пароль = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(x.PasswordUser))),
                Имя = x.Firstname,
                Фамилия = x.Lastname,
                x.Email,
            }).ToList();
            firstNameSearch.Visibility = Visibility.Visible;
            lastNameSearch.Visibility = Visibility.Visible;
            loginSearch.Visibility = Visibility.Visible;
            emailSearch.Visibility = Visibility.Visible;
            nameProductSearch.Visibility = Visibility.Collapsed;
            idProductSearch.Visibility = Visibility.Collapsed;
            adressSearch.Visibility = Visibility.Collapsed;
            currentTable = "Users";
        }

        private void tableAdmins_Click(object sender, RoutedEventArgs e)
        {
            addRow.Visibility = Visibility.Visible;
            editRow.Visibility = Visibility.Visible;
            searchCombobox.Text = "";
            dg.ItemsSource = App.db.Admins.Select(x => new
            {
                x.IdAdmin,
                Логин = x.LoginAdmin,
                Пароль = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(x.PasswordAdmin))),
                Имя = x.FirstnameAdmin,
                Фамилия = x.LastnameAdmin,
                x.EmailAdmin,
            }).ToList();
            firstNameSearch.Visibility = Visibility.Visible;
            lastNameSearch.Visibility = Visibility.Visible;
            loginSearch.Visibility = Visibility.Visible;
            emailSearch.Visibility = Visibility.Visible;
            nameProductSearch.Visibility = Visibility.Collapsed;
            idProductSearch.Visibility = Visibility.Collapsed;
            adressSearch.Visibility = Visibility.Collapsed;
            currentTable = "Admins";
        }

        private void tableProducts_Click(object sender, RoutedEventArgs e)
        {
            addRow.Visibility = Visibility.Visible;
            editRow.Visibility = Visibility.Hidden;
            searchCombobox.Text = "";
            dg.ItemsSource = App.db.Products.Select(x => new
            {
                x.IdProduct,
                Название = x.NameProduct,
                Тип = App.db.TypesProducts.FirstOrDefault(p => p.IdTypeProduct == x.IdTypeProduct).NameTypeProduct,
            }).ToList();
            firstNameSearch.Visibility = Visibility.Collapsed;
            lastNameSearch.Visibility = Visibility.Collapsed;
            loginSearch.Visibility = Visibility.Collapsed;
            emailSearch.Visibility = Visibility.Collapsed;
            nameProductSearch.Visibility = Visibility.Visible;
            idProductSearch.Visibility = Visibility.Collapsed;
            adressSearch.Visibility = Visibility.Collapsed;
            currentTable = "Products";
        }

        private void tableSpecifications_Click(object sender, RoutedEventArgs e)
        {
            addRow.Visibility = Visibility.Hidden;
            editRow.Visibility = Visibility.Hidden;
            searchCombobox.Text = "";
            dg.ItemsSource = App.db.Specifications.Select(x => new
            {
                x.IdSpecification,
                Товар = App.db.Products.FirstOrDefault(p => p.IdProduct == x.IdProduct).NameProduct,
                Спецификация = x.SpecificationName,
                Значение = x.SpecificationValue,
            }).ToList();
            firstNameSearch.Visibility = Visibility.Collapsed;
            lastNameSearch.Visibility = Visibility.Collapsed;
            loginSearch.Visibility = Visibility.Collapsed;
            emailSearch.Visibility = Visibility.Collapsed;
            nameProductSearch.Visibility = Visibility.Collapsed;
            idProductSearch.Visibility = Visibility.Visible;
            adressSearch.Visibility = Visibility.Collapsed;
            currentTable = "Specifications";
        }

        private void tableStock_Click(object sender, RoutedEventArgs e)
        {
            addRow.Visibility = Visibility.Collapsed;
            editRow.Visibility = Visibility.Visible;
            searchCombobox.Text = "";
            dg.ItemsSource = App.db.Stocks.Select(x => new
            {
                x.IdStock,
                Товар = App.db.Products.FirstOrDefault(z => z.IdProduct == x.IdProduct).NameProduct,
                Склад = App.db.Warehouses.FirstOrDefault(c => c.IdWarehouse  == x.IdWarehouse).NameWarehouse,
                Адрес = App.db.Warehouses.FirstOrDefault(p => p.IdWarehouse == x.IdWarehouse).Address,
                Колличество = x.Quantity,
            }).ToList();
            firstNameSearch.Visibility = Visibility.Collapsed;
            lastNameSearch.Visibility = Visibility.Collapsed;
            loginSearch.Visibility = Visibility.Collapsed;
            emailSearch.Visibility = Visibility.Collapsed;
            nameProductSearch.Visibility = Visibility.Collapsed;
            idProductSearch.Visibility = Visibility.Visible;
            adressSearch.Visibility = Visibility.Visible;
            currentTable = "Stocks";
        }

        private void seachButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string searchMessage = searchBox.Text;
                switch (searchCombobox.Text)
                {
                    case "По имени":
                        if (currentTable == "Users")
                        {
                            dg.ItemsSource = App.db.Users.Where(x => x.Firstname.Contains(searchMessage)).Select(x => new
                            {
                                x.IdUser,
                                Логин = x.LoginUser,
                                Пароль = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(x.PasswordUser))),
                                Имя = x.Firstname,
                                Фамилия = x.Lastname,
                                x.Email,
                            }).ToList();
                        }
                        else if (currentTable == "Admins")
                        {
                            dg.ItemsSource = App.db.Admins.Where(x => x.FirstnameAdmin.Contains(searchMessage)).Select(x => new
                            {
                                x.IdAdmin,
                                Логин = x.LoginAdmin,
                                Пароль = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(x.PasswordAdmin))),
                                Имя = x.FirstnameAdmin,
                                Фамилия = x.LastnameAdmin,
                                x.EmailAdmin,
                            }).ToList();
                        }
                        break;
                    case "По фамилии":
                        if (currentTable == "Users")
                        {
                            dg.ItemsSource = App.db.Users.Where(x => x.Lastname.Contains(searchMessage)).Select(x => new
                            {
                                x.IdUser,
                                Логин = x.LoginUser,
                                Пароль = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(x.PasswordUser))),
                                Имя = x.Firstname,
                                Фамилия = x.Lastname,
                                x.Email,
                            }).ToList();
                        }
                        else if (currentTable == "Admins")
                        {
                            dg.ItemsSource = App.db.Admins.Where(x => x.LastnameAdmin.Contains(searchMessage)).Select(x => new
                            {
                                x.IdAdmin,
                                Логин = x.LoginAdmin,
                                Пароль = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(x.PasswordAdmin))),
                                Имя = x.FirstnameAdmin,
                                Фамилия = x.LastnameAdmin,
                                x.EmailAdmin,
                            }).ToList();
                        }
                        break;
                    case "По логину":
                        if (currentTable == "Users")
                        {
                            dg.ItemsSource = App.db.Users.Where(x => x.LoginUser.Contains(searchMessage)).Select(x => new
                            {
                                x.IdUser,
                                Логин = x.LoginUser,
                                Пароль = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(x.PasswordUser))),
                                Имя = x.Firstname,
                                Фамилия = x.Lastname,
                                x.Email,
                            }).ToList();
                        }
                        else if (currentTable == "Admins")
                        {
                            dg.ItemsSource = App.db.Admins.Where(x => x.LoginAdmin.Contains(searchMessage)).Select(x => new
                            {
                                x.IdAdmin,
                                Логин = x.LoginAdmin,
                                Пароль = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(x.PasswordAdmin))),
                                Имя = x.FirstnameAdmin,
                                Фамилия = x.LastnameAdmin,
                                x.EmailAdmin,
                            }).ToList();
                        }
                        break;
                    case "По email":
                        if (currentTable == "Users")
                        {
                            dg.ItemsSource = App.db.Users.Where(x => x.Email.Contains(searchMessage)).Select(x => new
                            {
                                x.IdUser,
                                Логин = x.LoginUser,
                                Пароль = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(x.PasswordUser))),
                                Имя = x.Firstname,
                                Фамилия = x.Lastname,
                                x.Email,
                            }).ToList();
                        }
                        else if (currentTable == "Admins")
                        {
                            dg.ItemsSource = App.db.Admins.Where(x => x.EmailAdmin.Contains(searchMessage)).Select(x => new
                            {
                                x.IdAdmin,
                                Логин = x.LoginAdmin,
                                Пароль = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(x.PasswordAdmin))),
                                Имя = x.FirstnameAdmin,
                                Фамилия = x.LastnameAdmin,
                                x.EmailAdmin,
                            }).ToList();
                        }
                        break;
                    case "По названию":
                        if (currentTable == "Products")
                        {
                            dg.ItemsSource = App.db.Products.Where(x => x.NameProduct.Contains(searchMessage)).Select(x => new
                            {
                                x.IdProduct,
                                Название = x.NameProduct,
                                Тип = App.db.TypesProducts.FirstOrDefault(p => p.IdTypeProduct == x.IdTypeProduct).NameTypeProduct,
                            }).ToList();
                        }
                        break;
                    case "По товару":
                        if (currentTable == "Stocks")
                        {
                            dg.ItemsSource = App.db.Stocks.Select(x => new
                            {
                                x.IdStock,
                                Товар = App.db.Products.FirstOrDefault(z => z.IdProduct == x.IdProduct).NameProduct,
                                Склад = App.db.Warehouses.FirstOrDefault(c => c.IdWarehouse == x.IdWarehouse).NameWarehouse,
                                Адрес = App.db.Warehouses.FirstOrDefault(p => p.IdWarehouse == x.IdWarehouse).Address,
                                Колличество = x.Quantity,
                            }).Where(x => x.Товар.ToString().Contains(searchMessage)).ToList();
                        }
                        else if (currentTable == "Specifications")
                        {
                            dg.ItemsSource = App.db.Specifications.Select(x => new
                            {
                                x.IdSpecification,
                                Товар = App.db.Products.FirstOrDefault(p => p.IdProduct == x.IdProduct).NameProduct,
                                Спецификация = x.SpecificationName,
                                Значение = x.SpecificationValue,
                            }).Where(x => x.Товар.ToString().Contains(searchMessage)).ToList();
                        }
                        break;
                    case "По адресу":
                        if (currentTable == "Stocks")
                        {
                            dg.ItemsSource = App.db.Stocks.Select(x => new
                            {
                                x.IdStock,
                                Товар = App.db.Products.FirstOrDefault(z => z.IdProduct == x.IdProduct).NameProduct,
                                Склад = App.db.Warehouses.FirstOrDefault(c => c.IdWarehouse == x.IdWarehouse).NameWarehouse,
                                Адрес = App.db.Warehouses.FirstOrDefault(p => p.IdWarehouse == x.IdWarehouse).Address,
                                Колличество = x.Quantity,
                            }).Where(x => x.Адрес.ToString().Contains(searchMessage)).ToList();
                        }
                        break;
                    default:
                        MessageBox.Show("Вы не выбрали фильтр поиска");
                        break;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void addRow_Click(object sender, RoutedEventArgs e)
        {
            switch (currentTable)
            {
                case "Users":
                    NavigationService.Navigate(new AddRowsUsersPage());
                    break;
                case "Admins":
                    NavigationService.Navigate(new AddRowsAdminsPage());
                    break;
                case "Products":
                    NavigationService.Navigate(new AddRowsProductsPage());
                    break;
                default:
                    break;
            }
        }

        private void editRow_Click(object sender, RoutedEventArgs e)
        {
           
            switch (currentTable)
            {
                case "Users":
                    if (dg.SelectedIndex != -1)
                    {
                        dynamic selectedItem = dg.SelectedItem;
                        int selectedUserId = selectedItem.IdUser;
                        User selectedUser = App.db.Users.FirstOrDefault(u => u.IdUser == selectedUserId);

                        if (selectedUser != null)
                        {
                            EditUsersWindow editUsersWindow = new EditUsersWindow(selectedUser);
                            editUsersWindow.Show();
                        }
                        else
                        {
                            MessageBox.Show("Пользователь не найден в базе данных.");
                        }
                    }
                    else
                    {

                        MessageBox.Show("Пожалуйста, выберите пользователя для редактирования.");
                    }
                    break;
                case "Admins":
                    if (dg.SelectedIndex != -1)
                    {
                        dynamic selectedItem = dg.SelectedItem;
                        int selectedAdminId = selectedItem.IdAdmin;
                        Admin selectedAdmin = App.db.Admins.FirstOrDefault(u => u.IdAdmin == selectedAdminId);

                        if (selectedAdmin != null)
                        {
                            EditAdminsWindow editAdminsWindow = new EditAdminsWindow(selectedAdmin);
                            editAdminsWindow.Show();
                        }
                        else
                        {
                            MessageBox.Show("Пользователь не найден в базе данных.");
                        }
                    }
                    else
                    {

                        MessageBox.Show("Пожалуйста, выберите пользователя для редактирования.");
                    }
                    break;
                case "Stocks":
                    if (dg.SelectedIndex != -1)
                    {
                        dynamic selectedItem = dg.SelectedItem;
                        int selectedStockId = selectedItem.IdStock;
                        Stock selectedStock = App.db.Stocks.FirstOrDefault(u => u.IdStock == selectedStockId);

                        if (selectedStock != null)
                        {
                            EditStocksWindow editStocksWindow = new EditStocksWindow(selectedStock);
                            editStocksWindow.Show();
                        }
                        else
                        {
                            MessageBox.Show("Пользователь не найден в базе данных.");
                        }
                    }
                    else
                    {

                        MessageBox.Show("Пожалуйста, выберите пользователя для редактирования.");
                    }
                    break;
                default:
                    break;
            }
        }

        private void deleteRow_Click(object sender, RoutedEventArgs e)
        {
            switch (currentTable)
            {
                case "Users":
                    if (dg.SelectedIndex != -1)
                    {
                        dynamic selectedItem = dg.SelectedItem;
                        int selectedUserId = selectedItem.IdUser;
                        User selectedUser = App.db.Users.FirstOrDefault(u => u.IdUser == selectedUserId);

                        if (selectedUser != null)
                        {
                            App.db.Users.Remove(selectedUser);
                            App.db.SaveChanges();
                            dg.ItemsSource = App.db.Users.Select(x => new
                            {
                                x.IdUser,
                                Логин = x.LoginUser,
                                Пароль = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(x.PasswordUser))),
                                Имя = x.Firstname,
                                Фамилия = x.Lastname,
                                x.Email,
                            }).ToList();
                        }
                    }
                    else
                    {

                        MessageBox.Show("Пожалуйста, выберите пользователя для удаления.");
                    }
                    break;
                case "Admins":
                    if (dg.SelectedIndex != -1)
                    {
                        dynamic selectedItem = dg.SelectedItem;
                        int selectedAdminId = selectedItem.IdAdmin;
                        Admin selectedAdmin = App.db.Admins.FirstOrDefault(u => u.IdAdmin == selectedAdminId);

                        if (selectedAdmin != null)
                        {
                            App.db.Admins.Remove(selectedAdmin);
                            App.db.SaveChanges();
                            dg.ItemsSource = App.db.Admins.Select(x => new
                            {
                                x.IdAdmin,
                                Логин = x.LoginAdmin,
                                Пароль = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(x.PasswordAdmin))),
                                Имя = x.FirstnameAdmin,
                                Фамилия = x.LastnameAdmin,
                                x.EmailAdmin,
                            }).ToList();
                        }
                    }
                    else
                    {

                        MessageBox.Show("Пожалуйста, выберите пользователя для удаления.");
                    }
                    break;
                case "Products":
                    if (dg.SelectedIndex != -1)
                    {
                        dynamic selectedItem = dg.SelectedItem;
                        int selectedProductId = selectedItem.IdProduct;
                        Product selectedProduct = App.db.Products.FirstOrDefault(u => u.IdProduct == selectedProductId);

                        if (selectedProduct != null)
                        {
                            App.db.Products.Remove(selectedProduct);
                            App.db.SaveChanges();
                            dg.ItemsSource = App.db.Products.Select(x => new
                            {
                                x.IdProduct,
                                Название = x.NameProduct,
                                Тип = App.db.TypesProducts.FirstOrDefault(p => p.IdTypeProduct == x.IdTypeProduct).NameTypeProduct,
                            }).ToList();
                        }
                    }
                    else
                    {

                        MessageBox.Show("Пожалуйста, выберите пользователя для удаления.");
                    }
                    break;
                case "Specifications":
                    if (dg.SelectedIndex != -1)
                    {
                        dynamic selectedItem = dg.SelectedItem;
                        int selectedSpecificationId = selectedItem.IdSpecification;
                        Specification selectedSpecification = App.db.Specifications.FirstOrDefault(u => u.IdSpecification == selectedSpecificationId);

                        if (selectedSpecification != null)
                        {
                            App.db.Specifications.Remove(selectedSpecification);
                            App.db.SaveChanges();
                            dg.ItemsSource = App.db.Specifications.Select(x => new
                            {
                                x.IdSpecification,
                                Товар = App.db.Products.FirstOrDefault(p => p.IdProduct == x.IdProduct).NameProduct,
                                Спецификация = x.SpecificationName,
                                Значение = x.SpecificationValue,
                            }).ToList();
                        }
                    }
                    else
                    {

                        MessageBox.Show("Пожалуйста, выберите пользователя для удаления.");
                    }
                    break;
                case "Stocks":
                    if (dg.SelectedIndex != -1)
                    {
                        dynamic selectedItem = dg.SelectedItem;
                        int selectedStockId = selectedItem.IdStock;
                        Stock selectedStock = App.db.Stocks.FirstOrDefault(u => u.IdStock == selectedStockId);

                        if (selectedStock != null)
                        {
                            App.db.Stocks.Remove(selectedStock);
                            App.db.SaveChanges();
                            dg.ItemsSource = App.db.Stocks.Select(x => new
                            {
                                x.IdStock,
                                Товар = App.db.Products.FirstOrDefault(z => z.IdProduct == x.IdProduct).NameProduct,
                                Склад = App.db.Warehouses.FirstOrDefault(c => c.IdWarehouse == x.IdWarehouse).NameWarehouse,
                                Адрес = App.db.Warehouses.FirstOrDefault(p => p.IdWarehouse == x.IdWarehouse).Address,
                                Колличество = x.Quantity,
                            }).ToList();
                        }
                    }
                    else
                    {

                        MessageBox.Show("Пожалуйста, выберите пользователя для удаления.");
                    }
                    break;
                default:
                    break;
            }
        }

        private void adminsOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AdminOredersPage());
        }

        private void adminsTables_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AdminsTablesPage());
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

            dg.ItemsSource = App.db.OrdersHistories.Select(x => new
            {
                x.IdOrderHis,
                IdЗаказа = x.IdOrderOrder,
                Админ = App.db.Admins.FirstOrDefault(c => c.IdAdmin == x.AdminHistory).LoginAdmin,
                ДатаЗакрытия = App.db.Orders.FirstOrDefault(v => v.IdOrder == x.IdOrderOrder).DateEndOrder

            }).ToList();
        }

        private void result_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ResultPage());
        }
    }
}
