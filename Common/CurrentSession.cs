using QuanLyCafe.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCafe.Common
{
    public class CurrentSession
    {
        public static Account CurrentAccount { get; private set; }

        public static void SetCurrentUser(Account account)
        {
            CurrentAccount = account;
        }

        public static void Clear()
        {
            CurrentAccount = null;
        }

        public static bool IsLoggedIn => CurrentAccount != null;
        public static bool IsAdmin => IsLoggedIn && CurrentAccount.AccountType == 1;
    }
}
