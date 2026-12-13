using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;

namespace MukhametshinShoeStore
{
    public partial class Product
    {
        public string SizesList
        {
            get
            {
                if (StockItem == null || StockItem.Count == 0)
                    return "нет";
                return string.Join(", ", StockItem.Select(s => $"{s.Size.SizeDisplay} ({s.QuantityAvailable} шт.)"));
            }
        }

        public string SizesCount
        {
            get
            {
                int totalCount = StockItem.Sum(s => s.QuantityAvailable);
                if (totalCount > 5)
                    return "много";
                else
                    return "мало";
            }
        }

        public string ProductPhotoPath
        {
            get
            {
                if (string.IsNullOrEmpty(ProductImage))
                {
                    return null;
                }

                return $"/Images/{ProductImage.Trim()}";
            }
        }

        public int TotalStock
        {
            get
            {
                if (StockItem == null)
                    return 0;
                return StockItem.Sum(s => s.QuantityAvailable);
            }
        }

        public SolidColorBrush StockBackground
        {
            get
            {
                if (TotalStock <= 3)
                    return new SolidColorBrush(Colors.LightPink);
                return new SolidColorBrush(Colors.White);
            }
        }

        public decimal PriceWithDiscount
        {
            get
            {
                var startOfLastMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-1);
                var endOfLastMonth = startOfLastMonth.AddMonths(1).AddDays(-1);
                bool hasOrders = MuhametshinShoesDBEntities.GetContext().OrderItem.Any(oi =>
                    oi.StockItem.ProductID == this.ProductID
                    && oi.Order.OrderDate >= startOfLastMonth
                    && oi.Order.OrderDate <= endOfLastMonth);

                if (hasOrders)
                    return ProductPrice;
                else
                    return ProductPrice * 0.75m;
            }
        }

        public string DiscountText
        {
            get
            {
                return PriceWithDiscount < ProductPrice ? "Скидка 25%" : "";
            }
        }

        public string OldPriceText
        {
            get
            {
                return PriceWithDiscount < ProductPrice ? $"{ProductPrice} руб." : "";
            }
        }
    }
}