using QuanLyCafe.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCafe.DataBase.Repository
{
    public interface IAccountRepository
    {
        bool Login(string username, string password);
        Account GetByUsername(string username);
        bool CreateAccount(Account account);
        DataTable GetAllAccounts();
        bool UpdateAccount(Account account);
        bool DeleteAccount(string username);
    }
}
