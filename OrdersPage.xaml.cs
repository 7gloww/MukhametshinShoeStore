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
using System.Data.Entity;

namespace MukhametshinShoeStore
{
    public partial class OrdersPage : Page
    {
        private User _currentUser;

        public OrdersPage(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadOrders();
        }

        private void LoadOrders()
        {
            var context = MuhametshinShoesDBEntities.GetContext();
            var orders = context.Order.Include(o => o.User).ToList();
            OrderListView.ItemsSource = orders;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        private void OrderListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (OrderListView.SelectedItem is Order selectedOrder)
            {
                Manager.MainFrame.Navigate(new OrderDetailsPage(selectedOrder.OrderID, _currentUser));
            }
        }

        private void ViewOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null || (_currentUser.Role.RoleName != "Администратор" && _currentUser.Role.RoleName != "Менеджер"))
            {
                MessageBox.Show("Просмотр заказов доступен только Администратору и Менеджеру");
                return;
            }

            if (OrderListView.SelectedItem is Order selectedOrder)
            {
                Manager.MainFrame.Navigate(new OrderDetailsPage(selectedOrder.OrderID, _currentUser));
            }
            else
            {
                MessageBox.Show("Выберите заказ");
            }
        }

        private void DeleteOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            if (OrderListView.SelectedItem is Order selectedOrder)
            {
                var result = MessageBox.Show("Вы уверены, что хотите удалить этот заказ?", "Удаление",
                    MessageBoxButton.YesNo);

                if (result != MessageBoxResult.Yes)
                    return;

                var context = MuhametshinShoesDBEntities.GetContext();

                var itemsToDelete = context.OrderItem
                    .Where(i => i.OrderID == selectedOrder.OrderID)
                    .ToList();

                context.OrderItem.RemoveRange(itemsToDelete);

                var orderToDelete = context.Order.FirstOrDefault(o => o.OrderID == selectedOrder.OrderID);
                if (orderToDelete != null)
                {
                    context.Order.Remove(orderToDelete);
                }

                context.SaveChanges();

                LoadOrders();
            }
        }
    }
}