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

namespace Pr9.Pages
{
    /// <summary>
    /// Логика взаимодействия для Catalog.xaml
    /// </summary>
    public partial class Catalog : Page
    {
        public Catalog()
        {
            InitializeComponent();
            List<Product> products = Core.Context.Product.ToList();
            listProducts.ItemsSource= products;
            DataContext = this;
        }

        private void AddToCart_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            Button button = (Button)sender;
            Product product = (Product)button.DataContext;
            OrderItem found = null;
            foreach (OrderItem item in MainWindow.OrderItem)
            {
                if (item.ProductID == product.ID)
                {
                    found = item;
                    break;
                }
            }
            if (found != null)
            {
                found.Quantity += 1;
            }
            else
            {
                OrderItem newItem = new OrderItem();
                newItem.ProductID = product.ID;
                newItem.Product = product;
                newItem.Quantity = 1;
                newItem.Price = product.Price;
                MainWindow.OrderItem.Add(newItem);
            }
        }
    }
}
