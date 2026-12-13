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

namespace MukhametshinShoeStore
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginTextBox.Text))
            {
                MessageBox.Show("Введите логин!");
                return;
            }

            var user = MuhametshinShoesDBEntities.GetContext().User
                .FirstOrDefault(u => u.UserLogin == LoginTextBox.Text);

            if (user == null)
            {
                MessageBox.Show("Пользователь не найден!");
                return;
            }

            Manager.MainFrame.Navigate(new ProductPage(user));
        }

        private void GuestBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new ProductPage(null));
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            ProductPage.ClearOrderItems();
        }
    }
}