using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace MukhametshinShoeStore
{
    public partial class Order
    {
        public string UserFullName
        {
            get
            {
                if (User == null) return "";
                return $"{User.UserSurname} {User.UserName} {User.UserPatronymic}";
            }
        }
    }
}