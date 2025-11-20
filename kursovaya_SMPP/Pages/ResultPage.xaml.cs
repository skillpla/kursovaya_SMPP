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
    using Excel = Microsoft.Office.Interop.Excel;
    
    /// <summary>
    /// Логика взаимодействия для ResultPage.xaml
    /// </summary>
    public partial class ResultPage : Page
    {
        public ResultPage()
        {
            InitializeComponent();
        }

        private void adminsTables_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AdminsTablesPage());
        }

        private void adminsOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AdminOredersPage());
        }

        private void historyOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AdminOredersPage());
        }

        private void result_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ResultPage());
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

        private void requestOne_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var excelApp = new Excel.Application();
                excelApp.Workbooks.Add();
                Excel.Worksheet workSheet = (Excel.Worksheet)excelApp.ActiveSheet;


                workSheet.Cells[1, 2] = "Отчёт 'Закрытые заявки'";
                workSheet.Rows[1].Font.Bold = true;
                workSheet.Rows[1].Font.Size = 16;
                workSheet.Rows[1].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                workSheet.Range[workSheet.Cells[1, 2], workSheet.Cells[1, 9]].Merge();


                workSheet.Cells[2, 1] = "ID Заказа";
                workSheet.Cells[2, 2] = "Пользователь";
                workSheet.Cells[2, 3] = "Товар";
                workSheet.Cells[2, 4] = "Тип товара";
                workSheet.Cells[2, 5] = "Адрес";
                workSheet.Cells[2, 6] = "Количество";
                workSheet.Cells[2, 7] = "Статус";
                workSheet.Cells[2, 8] = "Администратор";
                workSheet.Cells[2, 9] = "Последняя активность";

                workSheet.Rows[2].Font.Bold = true;
                workSheet.Rows[2].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;


                var ordersData = App.db.OrdersHistories.Select(x => new
                {
                    x.IdOrderHis,
                    IdЗаказа = x.IdOrderOrder,
                    Пользователь = App.db.Users.FirstOrDefault(u => u.IdUser == App.db.Orders.FirstOrDefault(o => o.IdOrder == x.IdOrderOrder).IdUser).Firstname + " " +
                                   App.db.Users.FirstOrDefault(u => u.IdUser == App.db.Orders.FirstOrDefault(o => o.IdOrder == x.IdOrderOrder).IdUser).Lastname,
                    Товар = App.db.Products.FirstOrDefault(p => p.IdProduct == App.db.Orders.FirstOrDefault(o => o.IdOrder == x.IdOrderOrder).IdProduct).NameProduct,
                    ТипТовара = App.db.TypesProducts.FirstOrDefault(tp => tp.IdTypeProduct == App.db.Products.FirstOrDefault(p => p.IdProduct == App.db.Orders.FirstOrDefault(o => o.IdOrder == x.IdOrderOrder).IdProduct).IdTypeProduct).NameTypeProduct,
                    Адрес = App.db.Orders.FirstOrDefault(o => o.IdOrder == x.IdOrderOrder).UserAdress,
                    Количество = App.db.Orders.FirstOrDefault(o => o.IdOrder == x.IdOrderOrder).AmountProducts,
                    Статус = App.db.Orders.FirstOrDefault(o => o.IdOrder == x.IdOrderOrder).StatusOrder,
                    Админ = App.db.Admins.FirstOrDefault(c => c.IdAdmin == x.AdminHistory).FirstnameAdmin + " " +
                            App.db.Admins.FirstOrDefault(c => c.IdAdmin == x.AdminHistory).LastnameAdmin,
                    ПоследняяАктивность = App.db.AdminsStatuses.FirstOrDefault(s => s.IdAdminStatus == x.AdminHistory).LastActivity
                }).ToList();

    
                var bestWorker = App.db.OrdersHistories
                    .GroupBy(x => x.AdminHistory)
                    .Select(g => new
                    {
                        AdminId = g.Key,
                        AdminName = App.db.Admins.FirstOrDefault(a => a.IdAdmin == g.Key).FirstnameAdmin + " " +
                                    App.db.Admins.FirstOrDefault(a => a.IdAdmin == g.Key).LastnameAdmin,
                        OrdersCount = g.Count()
                    })
                    .OrderByDescending(g => g.OrdersCount)
                    .FirstOrDefault();

              
                for (int i = 0; i < ordersData.Count; i++)
                {
                    var row = ordersData[i];

                    workSheet.Cells[i + 3, 1] = row.IdЗаказа;
                    workSheet.Cells[i + 3, 2] = row.Пользователь;
                    workSheet.Cells[i + 3, 3] = row.Товар;
                    workSheet.Cells[i + 3, 4] = row.ТипТовара;
                    workSheet.Cells[i + 3, 5] = row.Адрес;
                    workSheet.Cells[i + 3, 6] = row.Количество;
                    workSheet.Cells[i + 3, 7] = row.Статус;
                    workSheet.Cells[i + 3, 8] = row.Админ;
                    workSheet.Cells[i + 3, 9] = row.ПоследняяАктивность != null ? row.ПоследняяАктивность.ToString("yyyy-MM-dd HH:mm:ss") : "Не указано";
                }

       
                workSheet.Cells[2, 11] = "Лучший работник";
                workSheet.Cells[2, 11].Font.Bold = true;

      
                if (bestWorker != null)
                {
                    workSheet.Cells[3, 11] = $"Имя: {bestWorker.AdminName}";
                    workSheet.Cells[4, 11] = $"Закрытых заявок: {bestWorker.OrdersCount}";
                }
                else
                {
                    workSheet.Cells[3, 11] = "Нет данных";
                }


                workSheet.Columns.AutoFit();


                excelApp.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта в Excel: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }


        }

        private void requestTwo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var excelApp = new Excel.Application();
                excelApp.Workbooks.Add();
                Excel.Worksheet workSheet = (Excel.Worksheet)excelApp.ActiveSheet;

                // Заголовок отчета
                workSheet.Cells[1, 2] = "Анализ популярности товаров";
                workSheet.Rows[1].Font.Bold = true;
                workSheet.Rows[1].Font.Size = 16;
                workSheet.Rows[1].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                workSheet.Range[workSheet.Cells[1, 2], workSheet.Cells[1, 5]].Merge();

                // Заголовки столбцов
                workSheet.Cells[2, 1] = "Название продукта";
                workSheet.Cells[2, 2] = "Тип продукта";
                workSheet.Cells[2, 3] = "Общее количество продаж";
                workSheet.Cells[2, 4] = "Доля от общих продаж (%)";

                workSheet.Rows[2].Font.Bold = true;
                workSheet.Rows[2].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                // Данные для отчета
                var productsData = App.db.Orders
                    .Where(o => o.StatusOrder == "Закрыта")
                    .GroupBy(o => new
                    {
                        ProductName = App.db.Products.FirstOrDefault(p => p.IdProduct == o.IdProduct).NameProduct,
                        ProductType = App.db.TypesProducts.FirstOrDefault(tp => tp.IdTypeProduct == App.db.Products.FirstOrDefault(p => p.IdProduct == o.IdProduct).IdTypeProduct).NameTypeProduct
                    })
                    .Select(g => new
                    {
                        НазваниеПродукта = g.Key.ProductName,
                        ТипПродукта = g.Key.ProductType,
                        ОбщееКоличествоПродаж = g.Sum(x => x.AmountProducts),
                        ДоляОтОбщихПродаж = Math.Round((double)g.Sum(x => x.AmountProducts) * 100 /
                                          App.db.Orders.Where(o => o.StatusOrder == "Закрыта").Sum(o => o.AmountProducts), 2)
                    })
                    .OrderByDescending(p => p.ОбщееКоличествоПродаж)
                    .ToList();

                // Заполнение Excel
                for (int i = 0; i < productsData.Count; i++)
                {
                    var row = productsData[i];
                    workSheet.Cells[i + 3, 1] = row.НазваниеПродукта;
                    workSheet.Cells[i + 3, 2] = row.ТипПродукта;
                    workSheet.Cells[i + 3, 3] = row.ОбщееКоличествоПродаж;
                    workSheet.Cells[i + 3, 4] = row.ДоляОтОбщихПродаж;
                }

                // Автоширина столбцов
                workSheet.Columns.AutoFit();

                // Показать Excel
                excelApp.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при формировании отчета: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
    }
}
