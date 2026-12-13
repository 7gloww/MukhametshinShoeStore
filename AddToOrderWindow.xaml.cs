using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;

namespace MukhametshinShoeStore
{
    public partial class AddToOrderWindow : Window
    {
        private Product _product;
        private List<StockItem> _stockItems;

        public AddToOrderWindow(Product product)
        {
            InitializeComponent();
            _product = product;

            var context = MuhametshinShoesDBEntities.GetContext();

            _stockItems = context.StockItem
                .Where(s => s.ProductID == _product.ProductID && s.QuantityAvailable > 0)
                .Include(s => s.Size)
                .ToList();

            DataContext = _product;
            SizeCB.ItemsSource = _stockItems;

            if (_stockItems.Count > 0)
            {
                SizeCB.SelectedIndex = 0;
            }
            else
            {
                AvailableTB.Text = "нет в наличии";
                AddBtn.IsEnabled = false;
            }
        }

        private void SizeCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SizeCB.SelectedItem is StockItem si)
            {
                AvailableTB.Text = $"доступно: {si.QuantityAvailable}";
            }
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!(SizeCB.SelectedItem is StockItem si))
            {
                MessageBox.Show("Выберите размер");
                return;
            }

            if (!int.TryParse(QuantityTB.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Введите корректное количество");
                return;
            }

            int inBasket = ProductPage._orderItems.ContainsKey(si.StockItemID) ? ProductPage._orderItems[si.StockItemID] : 0;
            if (si.QuantityAvailable < inBasket + qty)
            {
                MessageBox.Show("Недостаточно товара на складе");
                return;
            }

            if (ProductPage._orderItems.ContainsKey(si.StockItemID))
                ProductPage._orderItems[si.StockItemID] += qty;
            else
                ProductPage._orderItems[si.StockItemID] = qty;

            MessageBox.Show($"Добавлено: {si.Product.ProductName}, размер {si.Size.SizeDisplay}, {qty} шт.");
            DialogResult = true;
            Close();
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}