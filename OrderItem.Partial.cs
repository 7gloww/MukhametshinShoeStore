using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace MukhametshinShoeStore
{
    public partial class OrderItem
    {
        public decimal TotalPrice
        {
            get
            {
                return StockItem.Product.ProductPrice * Quantity;
            }
        }
    }
}