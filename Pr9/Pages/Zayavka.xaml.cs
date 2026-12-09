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
    /// Логика взаимодействия для Zayavka.xaml
    /// </summary>
    public partial class Zayavka : Page
    {
        public Zayavka()
        {
            InitializeComponent();
            listItems.ItemsSource = MainWindow.OrderItem.Select(i => new
            {
                Product = i.Product,
                Quantity = i.Quantity,
                Price = i.Price,
                Sum = i.Price * i.Quantity
            }).ToList();

            textTotal.Text = $"Итого: {MainWindow.CartTotal} руб";
        }
        public void PlaceOrder()
        {
            if (string.IsNullOrWhiteSpace(txtLastname.Text) || string.IsNullOrWhiteSpace(txtFirstname.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtTown.Text) || string.IsNullOrWhiteSpace(txtStreet.Text) || string.IsNullOrWhiteSpace(txtHouseNumber.Text))
            {
                MessageBox.Show("Заполните ФИО, почту и адрес доставки.");
                return;
            }

            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Введите корректный email.");
                return;
            }

            if (!MainWindow.OrderItem.Any())
            {
                MessageBox.Show("Корзина пуста.");
                return;
            }

            if (!int.TryParse(txtHouseNumber.Text, out int houseNumber) ||
                !int.TryParse(txtApartmentNumber.Text, out int apartmentNumber))
            {
                MessageBox.Show("Дом и квартира должны быть числами.");
                return;
            }
            var address = new Address
            {
                Town = txtTown.Text.Trim(),
                Street = txtStreet.Text.Trim(),
                HouseNumber = houseNumber,
                ApartmentNumber = apartmentNumber
            };
            Core.Context.Address.Add(address);
            Core.Context.SaveChanges();

            var order = new Order
            {
                Firstname = txtFirstname.Text.Trim(),
                Lastname = txtLastname.Text.Trim(),
                Middlename = txtMiddlename.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                AddressID = address.ID,
                TotalPrice = Convert.ToInt32(MainWindow.CartTotal),
                OrderDate = DateTime.Now
            };
            Core.Context.Order.Add(order);
            Core.Context.SaveChanges();

            foreach (var item in MainWindow.OrderItem)
            {
                Core.Context.OrderItem.Add(new OrderItem
                {
                    OrderID = order.ID,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    Price = item.Price
                });
            }
            Core.Context.SaveChanges();

            MainWindow.OrderItem.Clear();
            MessageBox.Show("Заказ оформлен! Данные сохранены в БД.");
            NavigationService?.Navigate(new Catalog());
        }
    }
}
