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
    /// Логика взаимодействия для ColorAndOptions.xaml
    /// </summary>
    public partial class ColorAndOptions : Page
    {
        public ColorAndOptions()
        {
            InitializeComponent();
            ColorListBox.SelectedIndex = MainWindow.ColorIndex;
            for (int i = 0; i < MainWindow.options.Length; i++)
            {
                CheckBox cb = new CheckBox
                {
                    Content = $"{MainWindow.options[i]} — {MainWindow.optionprice[i]} руб",
                    Tag = i,
                    FontSize = 14,
                    Margin = new Thickness(0, 4, 0, 4),
                    IsChecked = MainWindow.SelectedOptionIndexes.Contains(i)
                };
                cb.Checked += OptionCheckBox_Changed;
                cb.Unchecked += OptionCheckBox_Changed;
                OptionsStackPanel.Children.Add(cb);
            }
        }
        private void ColorListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ListBox listBox && listBox.SelectedIndex >= 0)
            {
                MainWindow.ColorIndex = listBox.SelectedIndex;
            }
        }
        private void OptionCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox cb)
            {
                int index = (int)cb.Tag;
                if (cb.IsChecked == true && !MainWindow.SelectedOptionIndexes.Contains(index))
                    MainWindow.SelectedOptionIndexes.Add(index);
                else
                    MainWindow.SelectedOptionIndexes.Remove(index);
            }
        }
    }
}
