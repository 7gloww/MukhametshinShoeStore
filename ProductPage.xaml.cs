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
    public partial class ProductPage : Page
    {
        public User _currentUser;
        public static Dictionary<int, int> _orderItems = new Dictionary<int, int>();

        public ProductPage(User user = null)
        {
            InitializeComponent();

            _currentUser = user;

            if (user != null)
            {
                UserInfoTextBlock.Text = $"Вы вошли как: {user.UserSurname} {user.UserName} ({user.Role.RoleName})";
            }
            else
            {
                UserInfoTextBlock.Text = "Вы вошли как гость";
            }

            if (user != null && (user.Role.RoleName == "Менеджер" || user.Role.RoleName == "Администратор"))
            {
                AllOrdersBtn.Visibility = Visibility.Visible;
            }
            if (user != null && user.Role.RoleName == "Администратор")
            {
                AnalyticsBtn.Visibility = Visibility.Visible;
            }

            SortComboBox.SelectedIndex = 0;
            FilterComboBox.SelectedIndex = 0;

            UpdateProducts();
        }

        public static void ClearOrderItems()
        {
            _orderItems.Clear();
        }

        private void UpdateProducts()
        {
            var currentProducts = MuhametshinShoesDBEntities.GetContext().Product
                .Include(p => p.StockItem.Select(s => s.Size))
                .ToList();

            currentProducts = currentProducts.Where(m =>
                m.ProductName.ToLower().Contains(SearchTextBox.Text.ToLower()) ||
                m.ProductDescription.ToLower().Contains(SearchTextBox.Text.ToLower())).ToList();

            if (SortComboBox.SelectedIndex == 1)
            {
                currentProducts = currentProducts.OrderByDescending(m => m.PriceWithDiscount).ToList();
            }
            if (SortComboBox.SelectedIndex == 2)
            {
                currentProducts = currentProducts.OrderBy(m => m.PriceWithDiscount).ToList();
            }

            if (FilterComboBox.SelectedIndex == 1)
            {
                currentProducts = currentProducts.Where(m => m.Category.CategoryName == "Детская обувь").ToList();
            }
            if (FilterComboBox.SelectedIndex == 2)
            {
                currentProducts = currentProducts.Where(m => m.Category.CategoryName == "Женская обувь").ToList();
            }
            if (FilterComboBox.SelectedIndex == 3)
            {
                currentProducts = currentProducts.Where(m => m.Category.CategoryName == "Мужская обувь").ToList();
            }

            ProductListView.ItemsSource = currentProducts;

            UpdateShopBasketButtonVisibility();
        }

        private void UpdateShopBasketButtonVisibility()
        {
            if (_orderItems.Count > 0)
                ShopBasketBtn.Visibility = Visibility.Visible;
            else
                ShopBasketBtn.Visibility = Visibility.Collapsed;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (!(ProductListView.SelectedItem is Product selectedProduct))
                return;

            var picker = new AddToOrderWindow(selectedProduct);
            picker.Owner = Application.Current.MainWindow;
            picker.ShowDialog();

            UpdateShopBasketButtonVisibility();
        }

        private void ShopBasketBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_orderItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста");
                return;
            }

            var orderItems = new List<OrderItem>();
            var context = MuhametshinShoesDBEntities.GetContext();

            foreach (var pair in _orderItems)
            {
                var stockItem = context.StockItem
                    .Include(s => s.Product)
                    .Include(s => s.Size)
                    .FirstOrDefault(s => s.StockItemID == pair.Key);

                if (stockItem == null) continue;

                orderItems.Add(new OrderItem
                {
                    StockItemID = stockItem.StockItemID,
                    Quantity = pair.Value
                });
            }

            var orderWindow = new OrderWindow(orderItems, _currentUser);
            orderWindow.Owner = Application.Current.MainWindow;
            orderWindow.ShowDialog();

            if (orderWindow.DialogResult == true)
            {
                _orderItems.Clear();
                UpdateShopBasketButtonVisibility();
                UpdateProducts();
            }
        }

        private void ProductListView_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (_currentUser == null)
            {
                e.Handled = true;
            }
        }

        private void AllOrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new OrdersPage(_currentUser));
        }

        private void AnalyticsBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AnalyticsPage());
        }
    }
}