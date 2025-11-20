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
    /// Логика взаимодействия для EditStocksWindow.xaml
    /// </summary>
    public partial class EditStocksWindow : Window
    {
        private Stock _selectedStock;
        public EditStocksWindow(Stock selectedStock)
        {
            InitializeComponent();
            _selectedStock = selectedStock;
            item.Text = "Изменение склада: " + _selectedStock.IdWarehouse.ToString();


        }

        private void editRowU_Click(object sender, RoutedEventArgs e)
        {
            if (warehouseInput.Text != "" && quantInput.Text != "")
            {
                if(Convert.ToInt32(quantInput.Text) >= 0)
                {
                    _selectedStock.IdWarehouse = App.db.Warehouses.FirstOrDefault(w => w.NameWarehouse == warehouseInput.Text).IdWarehouse;
                    _selectedStock.Quantity = Convert.ToInt32(quantInput.Text);
                    MessageBox.Show(_selectedStock.IdWarehouse.ToString());
                    MessageBox.Show(_selectedStock.Quantity.ToString());
                    App.db.Stocks.Update(_selectedStock);
                    App.db.SaveChanges();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Это цифровое поле!");
                }
            }
            else
            {
                MessageBox.Show("Необходимо заполнить все поля!!");
            }


        }

        private void backBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
