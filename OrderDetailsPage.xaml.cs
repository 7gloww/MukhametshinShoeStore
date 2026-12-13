using System;
using System.Collections.Generic;
using System.Data.Entity;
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
    public partial class OrderDetailsPage : Page
    {
        private int _orderId;
        private User _currentUser;
        private DateTime _oldOrderDate;

        public OrderDetailsPage(int orderId, User user)
        {
            InitializeComponent();
            _orderId = orderId;
            _currentUser = user;

            var context = MuhametshinShoesDBEntities.GetContext();

            var order = context.Order.Include(o => o.User).FirstOrDefault(o => o.OrderID == _orderId);
            if (order != null)
            {
                OrderNumberTB.Text = order.OrderNumber.ToString();
                ClientNameTB.Text = $"{order.User.UserSurname} {order.User.UserName} {order.User.UserPatronymic}";
            }

            var orderItems = context.OrderItem
                .Where(oi => oi.OrderID == _orderId)
                .Include(oi => oi.StockItem.Product)
                .Include(oi => oi.StockItem.Size)
                .ToList();

            OrderDateDP.SelectedDate = order.OrderDate;
            _oldOrderDate = order.OrderDate;
            OrderDetailsListView.ItemsSource = orderItems;

            decimal totalSum = orderItems.Sum(oi => oi.StockItem.Product.ProductPrice * oi.Quantity);
            TotalSumTB.Text = "Итого: " + totalSum.ToString("0.00") + " руб.";

            if (user != null && user.Role.RoleName != "Администратор")
            {
                OrderDateDP.IsEnabled = false;
            }
        }

        private void UpdateTotalSum()
        {
            if (OrderDetailsListView.ItemsSource is List<OrderItem> items)
            {
                decimal totalSum = items.Sum(oi => oi.StockItem.Product.ProductPrice * oi.Quantity);
                TotalSumTB.Text = "Итого: " + totalSum.ToString("0.00") + " руб.";
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null || _currentUser.Role.RoleName != "Администратор")
            {
                MessageBox.Show("Редактировать заказ может только Администратор!");
                return;
            }

            Button button = sender as Button;
            OrderItem item = button.DataContext as OrderItem;
            if (item == null) return;

            var result = MessageBox.Show("Удалить этот товар из заказа?", "Удаление", MessageBoxButton.YesNo);
            if (result != MessageBoxResult.Yes) return;

            var context = MuhametshinShoesDBEntities.GetContext();

            var itemToDelete = context.OrderItem.FirstOrDefault(i => i.OrderItemID == item.OrderItemID);
            if (itemToDelete != null)
            {
                var stock = context.StockItem.FirstOrDefault(s => s.StockItemID == itemToDelete.StockItemID);
                if (stock != null)
                {
                    stock.QuantityAvailable += itemToDelete.Quantity;
                }

                context.OrderItem.Remove(itemToDelete);
                context.SaveChanges();
            }

            var orderItems = context.OrderItem
                .Where(oi => oi.OrderID == _orderId)
                .Include(oi => oi.StockItem.Product)
                .Include(oi => oi.StockItem.Size)
                .ToList();

            OrderDetailsListView.ItemsSource = orderItems;
            UpdateTotalSum();

            if (orderItems.Count == 0)
            {
                var orderToDelete = context.Order.FirstOrDefault(o => o.OrderID == _orderId);

                if (orderToDelete != null)
                {
                    context.Order.Remove(orderToDelete);
                    context.SaveChanges();
                }

                MessageBox.Show("Все товары удалены");
                Manager.MainFrame.GoBack();
            }
        }

        private void OrderDateDP_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (OrderDateDP.SelectedDate == null || _orderId == 0)
                return;
            if (OrderDateDP.SelectedDate > DateTime.Today)
            {
                MessageBox.Show("Дата заказа не может быть в будущем");
                OrderDateDP.SelectedDate = _oldOrderDate;
                return;
            }
            var order = MuhametshinShoesDBEntities.GetContext().Order.FirstOrDefault(o => o.OrderID == _orderId);

            if (order != null)
            {
                order.OrderDate = OrderDateDP.SelectedDate.Value;
                _oldOrderDate = OrderDateDP.SelectedDate.Value;
                MuhametshinShoesDBEntities.GetContext().SaveChanges();
            }
        }
    }
}