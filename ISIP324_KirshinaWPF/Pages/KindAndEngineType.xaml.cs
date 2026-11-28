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
    /// Логика взаимодействия для KindAndEngineType.xaml
    /// </summary>
    public partial class KindAndEngineType : Page
    {
        public KindAndEngineType()
        {
            InitializeComponent();
            ModelListBox.SelectedIndex = MainWindow.ModelIndex;
            Model2ListBox.SelectedIndex = MainWindow.EngineIndex;
        }
        private void ModelListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ListBox listBox && listBox.SelectedIndex >= 0)
            {
                MainWindow.ModelIndex = listBox.SelectedIndex;
            }
        }
        private void Model2ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ListBox listBox && listBox.SelectedIndex >= 0)
            {
                MainWindow.EngineIndex = listBox.SelectedIndex;
            }
        }
    }
}
