using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace MukhametshinShoeStore
{
    public partial class User
    {
        public string UserFullName
        {
            get
            {
                return $"{UserSurname} {UserName} {UserPatronymic}";
            }
        }
    }
}