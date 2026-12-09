using Pr9.Pages;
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

namespace Pr9
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int currentStep = 1;
        public MainWindow()
        {
            InitializeComponent();
            //MainFrame.Navigate(new Pages.KindAndEngineType());
        }
        private void BackButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }

        private void MainFrame_OnNavigated(object sender, NavigationEventArgs e)
        {
            BackButton.Visibility = MainFrame.CanGoBack ? Visibility.Visible : Visibility.Collapsed;

            if (e.Content is Catalog)
            {
                currentStep = 1;
                NextButton.Content = "Далее";
                NextButton.IsEnabled = true;
            }
            else if (e.Content is Korzina)
            {
                currentStep = 2;
                NextButton.Content = "Далее";
                NextButton.IsEnabled = true;
            }
            else if (e.Content is Zayavka)
            {
                currentStep = 3;
                NextButton.Content = "Отправить заявку";
            }
        }
        public static decimal CartTotal => OrderItem.Sum(i => i.Price * i.Quantity);
        public static List<OrderItem> OrderItem = new List<OrderItem>();
        private void NextButton_OnClick(object sender, RoutedEventArgs e)
        {
            switch (currentStep)
            {
                case 1:
                    MainFrame.Navigate(new Korzina());
                    break;
                case 2:
                    MainFrame.Navigate(new Zayavka());
                    break;
                case 3:
                    if (MainFrame.Content is Zayavka zayavka)
                        zayavka.PlaceOrder();
                    break;
            }
        }
    }
}
