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
    /// Логика взаимодействия для Zayavka.xaml
    /// </summary>
    public partial class Zayavka : Page
    {
        public Zayavka()
        {
            InitializeComponent();
            namebox.Text = MainWindow.ClientName;
            phonebox.Text = MainWindow.ClientPhone;
            mailbox.Text = MainWindow.ClientEmail;
            CheckValid();
        }
        private void namebox_TextChanged(object sender, TextChangedEventArgs e)
        {
            MainWindow.ClientName = namebox.Text;
            CheckValid();
        }
        private void phonebox_TextChanged(object sender, TextChangedEventArgs e)
        {
            MainWindow.ClientPhone = phonebox.Text;
            CheckValid();
        }

        private void mailbox_TextChanged(object sender, TextChangedEventArgs e)
        {
            MainWindow.ClientEmail = mailbox.Text;
            CheckValid();
        }
        private bool IsValid
        {
            get
            {
                bool isNameValid = MainWindow.ClientName.Trim().Length >= 3;
                string cleanPhone = MainWindow.ClientPhone.Trim();
                bool isPhoneValid = cleanPhone.Length >= 10 && cleanPhone.All(char.IsDigit);
                bool isEmailValid = MainWindow.ClientEmail.Contains("@") && MainWindow.ClientEmail.Contains(".");
                return isNameValid && isPhoneValid && isEmailValid;
            }
        }

        private void CheckValid()
        {
            MainWindow win = Application.Current.MainWindow as MainWindow;
            if (win != null)
                win.UpdateSubmitButton(IsValid);
        }
    }
}
