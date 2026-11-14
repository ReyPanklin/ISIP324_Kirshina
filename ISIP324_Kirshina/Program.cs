using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_Kirshina
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("GMWOG");
                Console.WriteLine("1. Регистрация");
                Console.WriteLine("2. Войти в аккаунт");
                Console.WriteLine("3. Просмотр товаров");
                Console.WriteLine("4. Корзина и покупки");
                Console.WriteLine("5. Мои заказы");
                Console.WriteLine("0. Выход");
                Console.WriteLine("Выбор ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Registration();
                        break;
                    case "2":
                        Login();
                        break;
                    case "3":
                        ShowProducts();
                        break;
                    case "4":
                        if (currentUser == null)
                        {
                            Console.WriteLine("Сначала войдите в аккаунт!");
                        }
                }

            }
            //List<User> users = Core.Context.User.ToList();
            //List<Order> orders = Core.Context.Order.ToList();
            //List<OrderDetail> orderdetails = Core.Context.OrderDetail.ToList();
            //List<Cart> carts = Core.Context.Cart.ToList();
            //List<CartItem> cartitems = Core.Context.CartItem.ToList();
            //List<Product> products = Core.Context.Product.ToList();
            //List<Category> categories = Core.Context.Category.ToList();
            //List<PVZ> pvzs = Core.Context.PVZ.ToList();
            //List<Address> adresses = Core.Context.Address.ToList();
            //List<Status> statuses = Core.Context.Status.ToList();
            //User newUser = new User
            //{
            //    Login = Console.ReadLine(),
            //    Password = Console.ReadLine()
            //};
            //Core.Context.User.Add(newUser);
            //Core.Context.SaveChanges();

            //Address newAddress = new Address
            //{
            //    Street = Console.ReadLine(),
            //    HouseNumber = Console.ReadLine()
            //};
            //Core.Context.Address.Add(newAddress);
            //Core.Context.SaveChanges();




            //Order newOrder = new Order
            //{
            //    UserID = 1,
            //    OrderNumber = "0001",
            //    OrderDate = DateTime.Now,
            //    PVZID = 1,
            //    OrderDetailID = 1
            //};
        }
    }
}
