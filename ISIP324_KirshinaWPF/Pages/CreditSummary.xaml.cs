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

namespace ISIP324_KirshinaWPF.Pages
{
    /// <summary>
    /// Логика взаимодействия для CreditSummary.xaml
    /// </summary>
    public partial class CreditSummary : Page
    {
        public CreditSummary()
        {
            InitializeComponent();
            InitialPaymentSlider.ValueChanged += Sliders_ValueChanged;
            LoanTermSlider.ValueChanged += Sliders_ValueChanged;
            InitialPaymentSlider.Value = MainWindow.InitialPaymentPercent;
            LoanTermSlider.Value = MainWindow.LoanTerm;

            UpdateTexts();
        }

        private void Sliders_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (sender is Slider slider)
            {
                if (slider == InitialPaymentSlider)
                    MainWindow.InitialPaymentPercent = Convert.ToInt32(slider.Value);
                else if (slider == LoanTermSlider)
                    MainWindow.LoanTerm = Convert.ToInt32(slider.Value);

                UpdateTexts();
            }
        }

        private void UpdateTexts()
        {
            if (InitialPaymentPercentLabel == null) return;

            InitialPaymentPercentLabel.Text = $"{MainWindow.InitialPaymentPercent}%";
            LoanTermLabel.Text = $"{MainWindow.LoanTerm} мес. (от 12 до 96 мес.)";

            CarTotalPriceTextBlock.Text = $"Стоимость автомобиля: {MainWindow.TotalPrice} ₽";
            InitialPaymentAmountTextBlock.Text = $"Первоначальный взнос: {MainWindow.InitialPayment} ₽";
            LoanAmountTextBlock.Text = $"Сумма кредита: {MainWindow.LoanAmount} ₽";
            MonthlyPaymentTextBlock.Text = $"Ежемесячный платёж: {MainWindow.MonthlyPayment} ₽";
        }
    }
}
