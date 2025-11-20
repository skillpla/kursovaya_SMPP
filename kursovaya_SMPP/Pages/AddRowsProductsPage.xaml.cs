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
    /// Логика взаимодействия для AddRowsProductsPage.xaml
    /// </summary>
    public partial class AddRowsProductsPage : Page
    {
        public AddRowsProductsPage()
        {
            InitializeComponent();
        }

        private void addRow_Click(object sender, RoutedEventArgs e)
        {
            if ((nameProduct.Text != "" && typeComboBox.Text != "" && specName.Text != "" && specValue.Text != ""))
            {
                int id = 0;
                if (typeComboBox.Text == "Предмет")
                {
                    id = 2;
                }
                else if (typeComboBox.Text == "Услуга")
                {
                    id = 1;
                }

                if (App.db.Products.Count(x => x.NameProduct == nameProduct.Text) >= 2)
                {
                    MessageBox.Show("Товар уже существует как 'предмет' и 'услуга'");
                }
                else if (App.db.Products.Any(x => x.NameProduct == nameProduct.Text && x.IdTypeProduct == id))
                {
                    MessageBox.Show("Выберите другой тип");
                }
                else
                {
                    var existingProduct = App.db.Products
                        .FirstOrDefault(x => x.NameProduct == nameProduct.Text && x.IdTypeProduct == id);

                    if (existingProduct == null)
                    {
                        var newProduct = new Product
                        {
                            NameProduct = nameProduct.Text,
                            IdTypeProduct = id,
                        };
                        App.db.Products.Add(newProduct);
                        App.db.SaveChanges(); 

                        existingProduct = newProduct; 
                    }

                    App.db.Specifications.Add(new Specification
                    {
                        IdProduct = existingProduct.IdProduct,
                        SpecificationName = specName.Text,
                        SpecificationValue = specValue.Text,
                    });
                    App.db.Stocks.Add(new Stock
                    {
                        IdProduct = existingProduct.IdProduct,
                        IdWarehouse = 1,
                        Quantity = 0,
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
            NavigationService.Navigate(new AdminsTablesPage());
        }
    }
}
