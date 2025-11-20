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
    /// Логика взаимодействия для AdminOredersPage.xaml
    /// </summary>
    public partial class AdminOredersPage : Page
    {
        private Order _selectedItem;
        public AdminOredersPage()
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
                Статус = x.StatusOrder
            }).ToList();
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

        private void adminsOrders_Click(object sender, RoutedEventArgs e)
        {
            title.Text = "Управление заявками";
            sortBtn.Visibility = Visibility.Visible;
            statusCombobox.Visibility = Visibility.Visible;
            editRow.Visibility = Visibility.Visible;
            NavigationService.Navigate(new AdminOredersPage());
        }

        private void seachButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string searchMessage = searchBox.Text;
                switch (searchCombobox.Text)
                {
                    case "По имени":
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
                            Статус = x.StatusOrder
                        }).Where(x => x.Пользователь.Contains(searchMessage)).ToList();

                        break;
                    case "По товару":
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
                            Статус = x.StatusOrder
                        }).Where(x => x.Товар.Contains(searchMessage)).ToList();
                        break;
                    case "По адресу":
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
                            Статус = x.StatusOrder
                        }).Where(x => x.Адрес.Contains(searchMessage)).ToList();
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


        private void editRow_Click(object sender, RoutedEventArgs e)
        {
            var admin = App.CurrentAdmin;

            if (dg.SelectedIndex != -1)
            {
                dynamic selectedItem = dg.SelectedItem;
                int selectedOrderId = selectedItem.IdOrder;
                
                Order selectedOrder = App.db.Orders.FirstOrDefault(u => u.IdOrder == selectedOrderId);
                if (selectedOrder != null && statusCombobox.Text != null)
                {
                    var stockRecord = App.db.Stocks.FirstOrDefault(s => s.IdProduct == selectedOrder.IdProduct);
                    if (stockRecord == null || stockRecord.Quantity < selectedOrder.AmountProducts)
                    {
                        MessageBox.Show("Недостаточно товара на складе для выполнения заказа.");
                        return;
                    }
                    else
                    {
                        selectedOrder.StatusOrder = statusCombobox.Text;
                        App.db.Orders.Update(selectedOrder);
                        App.db.SaveChanges();
                        if (statusCombobox.Text == "В процессе")
                        {
                            var warehouseName = App.db.Warehouses.FirstOrDefault(w => w.IdWarehouse == stockRecord.IdWarehouse).NameWarehouse;
                            if (warehouseName != null)
                            {
                                MessageBox.Show($"Товар есть на складе: {warehouseName}");
                            }
                            stockRecord.Quantity -= selectedOrder.AmountProducts;
                            App.db.Stocks.Update(stockRecord);
                        }
                        else if (statusCombobox.Text == "Закрыта")
                        {
                            selectedOrder.DateEndOrder = DateOnly.FromDateTime(DateTime.Now);
                            App.db.OrdersHistories.Add(new OrdersHistory
                            {
                                IdOrderOrder = selectedOrder.IdOrder,
                                AdminHistory = admin.IdAdmin
                            });
                        }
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
                        }).ToList();
                        App.db.Orders.Update(selectedOrder);
                        App.db.SaveChanges();
                    }
                }
            }
            else
            {

                MessageBox.Show("Пожалуйста, выберите пользователя для редактирования.");
            }
        }

        private void sortBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sortComboBox.Text != null)
            {
                if (sortComboBox.Text == "По открытой")
                {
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
                        Статус = x.StatusOrder
                    }).Where(x => x.Статус == "Открыта").ToList();
                }
                else if (sortComboBox.Text == "По закрытой")
                {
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
                        Статус = x.StatusOrder
                    }).Where(x => x.Статус == "Закрыта").ToList();
                }
                else if (sortComboBox.Text == "В процессе")
                {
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
                        Статус = x.StatusOrder
                    }).Where(x => x.Статус == "В процессе").ToList();
                }
            }
            else if (sortComboBox.Text == null)
            {
                MessageBox.Show("Вы не выбрали метод сортировки");
            }
        }

        private void historyOrders_Click(object sender, RoutedEventArgs e)
        {
            title.Text = "История закрытых заявок";
            sortBtn.Visibility = Visibility.Hidden;
            sortComboBox.Visibility = Visibility.Hidden;
            statusCombobox.Visibility = Visibility.Hidden;
            editRow.Visibility = Visibility.Hidden;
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
