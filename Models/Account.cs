using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCafe.Models
{
    public class Account
    {
        public string UserName { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public string PassWord { get; set; } = "";
        public int AccountType { get; set; }
    }
}
