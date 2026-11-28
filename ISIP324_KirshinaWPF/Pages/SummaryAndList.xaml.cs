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
    /// Логика взаимодействия для SummaryAndList.xaml
    /// </summary>
    public partial class SummaryAndList : Page
    {
        public SummaryAndList()
        {
            InitializeComponent();
            string optionsText = "";
            if (MainWindow.SelectedOptionIndexes.Count == 0)
            {
                optionsText = "  Не выбраны";
            }
            else
            {
                foreach (int idx in MainWindow.SelectedOptionIndexes)
                {
                    optionsText += $"-{MainWindow.options[idx]} (+{MainWindow.optionprice[idx]} руб)\n";
                }
            }
            string summary =
                $"Модель: {MainWindow.model[MainWindow.ModelIndex]}\n" +
                $"Двигатель: {MainWindow.engine[MainWindow.EngineIndex]} (+{MainWindow.EnginePrice} ₽)\n" +
                $"Цвет: {MainWindow.color[MainWindow.ColorIndex]} (+{MainWindow.ColorPrice} ₽)\n" +
                $"Опции:{optionsText}" +
                $"\n--------------------------------------\n" +
                $"Базовая стоимость: {MainWindow.BasePrice} руб\n" +
                $"Двигатель: {MainWindow.EnginePrice} руб\n" +
                $"Цвет: {MainWindow.ColorPrice} руб\n" +
                $"Дополнительные опции: {MainWindow.OptionsPrice} руб\n" +
                $"ИТОГО: {MainWindow.TotalPrice} руб";
            SummaryTextBlock.Text = summary;
        }
    }
}
