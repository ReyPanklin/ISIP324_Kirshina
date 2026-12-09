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
    /// Логика взаимодействия для Korzina.xaml
    /// </summary>
    public partial class Korzina : Page
    {
        public Korzina()
        {
            InitializeComponent();
            listOrders.ItemsSource = MainWindow.OrderItem.Select(i => new
            {
                Product = i.Product,
                Quantity = i.Quantity,
                Price = i.Price,
                Sum = i.Price * i.Quantity
            }).ToList();

            textTotal.Text = $"Итого: {MainWindow.CartTotal} руб";
            DataContext = this;
        }
    }
}
