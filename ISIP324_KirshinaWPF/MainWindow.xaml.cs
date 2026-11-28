using ISIP324_KirshinaWPF.Pages;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Navigation;

namespace ISIP324_KirshinaWPF
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static string[] model = { "Lada Vesta", "BMW", "Peugiot" };
        public static int[] modelprice = { 1500000, 3200000, 4000000 };
        public static string[] engine = { "Электрический", "Дизельный", "Бензиновый" };
        public static int[] engineprice = { 500000, 200000, 150000 };
        public static string[] color = { "Красный", "Зеленый", "Черный", "Желтый", "Синий"};
        public static int[] colorprice = { 11500, 10000, 9000, 12000, 10250};
        public static string[] options = { "Сиденье с подогревом", "Руль с подогревом", "Педали с подогревом", "Окно с подогревом", "Багажник с подогревом", "Коробка передач с подогревом"};
        public static int[] optionprice = { 50000, 30000, 25000, 18000, 35000, 27000 };

        public static int ModelIndex = 0;
        public static int EngineIndex = 0;
        public static int ColorIndex = 0;
        public static List<int> SelectedOptionIndexes = new List<int>();

        public static int InitialPaymentPercent = 10;
        public static int LoanTerm = 24;

        public static string ClientName = "";
        public static string ClientPhone = "";
        public static string ClientEmail = "";

        public static int BasePrice => modelprice[ModelIndex];
        public static int EnginePrice => engineprice[EngineIndex];
        public static int ColorPrice => colorprice[ColorIndex];
        public static int OptionsPrice
        {
            get
            {
                int sum = 0;
                foreach (int i in SelectedOptionIndexes)
                    sum += optionprice[i];
                return sum;
            }
        }

        public static int TotalPrice => BasePrice + EnginePrice + ColorPrice + OptionsPrice;
        public static int InitialPayment => TotalPrice * InitialPaymentPercent / 100;
        public static int LoanAmount => TotalPrice - InitialPayment;
        public static int MonthlyPayment => LoanAmount / LoanTerm;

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

            if (e.Content is KindAndEngineType) { 
                ProgrBar.Value = 1;
                currentStep = 1;
                NextButton.Content = "Далее";
                NextButton.IsEnabled = true;
            } else if (e.Content is ColorAndOptions) {
                ProgrBar.Value = 2;
                currentStep = 2;
                NextButton.Content = "Далее";
                NextButton.IsEnabled = true;
            } else if (e.Content is SummaryAndList) {
                ProgrBar.Value = 3;
                currentStep = 3;
                NextButton.Content = "Далее";
                NextButton.IsEnabled = true;
            } else if (e.Content is CreditSummary) {
                ProgrBar.Value = 4;
                currentStep = 4;
                NextButton.Content = "Далее";
                NextButton.IsEnabled = true;
            } else if (e.Content is Zayavka)
            {
                ProgrBar.Value = 5;
                currentStep = 5;
                NextButton.Content = "Отправить заявку";
            }
        }
        private void NextButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (currentStep == 5)
            {
                string optionsText = "Не выбраны";
                if (MainWindow.SelectedOptionIndexes.Count > 0)
                {
                    optionsText = "";
                    foreach (int idx in MainWindow.SelectedOptionIndexes)
                    {
                        optionsText += MainWindow.options[idx] + ", ";
                    }
                    optionsText = optionsText.TrimEnd(',', ' ');
                }

                string message = $"{ClientName}, заявка успешно оформлена!\n" +
                                 $"Модель: {MainWindow.model[MainWindow.ModelIndex]}\n" +
                                 $"Двигатель: {MainWindow.engine[MainWindow.EngineIndex]}\n" +
                                 $"Цвет: {MainWindow.color[MainWindow.ColorIndex]}\n" +
                                 $"Опции: {optionsText}\n" +
                                 $"Первоначальный взнос: {MainWindow.InitialPaymentPercent}%\n" +
                                 $"Срок кредита: {MainWindow.LoanTerm} мес.\n" +
                                 $"Ежемесячный платёж: {MainWindow.MonthlyPayment} руб\n\n" +
                                 $"ИТОГО: {MainWindow.TotalPrice} руб";

                MessageBox.Show(message, "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                ResetConfiguration();
                MainFrame.Navigate(new KindAndEngineType());
                return;
            }

            switch (currentStep)
            {
                case 1:
                    MainFrame.Navigate(new ColorAndOptions());
                    break;
                case 2:
                    MainFrame.Navigate(new SummaryAndList());
                    break;
                case 3:
                    MainFrame.Navigate(new CreditSummary());
                    break;
                case 4:
                    MainFrame.Navigate(new Zayavka());
                    break;
            }
        }
        public void UpdateSubmitButton(bool isEnabled)
        {
            NextButton.IsEnabled = isEnabled;
        }
        private void ResetConfiguration()
        {
            ModelIndex = 0;
            EngineIndex = 0;
            ColorIndex = 0;
            SelectedOptionIndexes.Clear();
            ClientName = "";
            ClientPhone = "";
            ClientEmail = "";
        }
    }
}
