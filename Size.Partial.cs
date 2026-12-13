using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace MukhametshinShoeStore
{
    public partial class Size
    {
        public string SizeDisplay
        {
            get
            {
                return SizeValue.ToString("0.#").Replace(",", ".");
            }
        }
    }
}