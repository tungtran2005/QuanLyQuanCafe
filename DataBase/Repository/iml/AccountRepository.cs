using QuanLyCafe.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCafe.DataBase.Repository
{
    internal class AccountRepository : IAccountRepository
    {
        public bool CreateAccount(Account account)
        {
            string query = "INSERT INTO dbo.Account (UserName, PassWord, DisplayName, AccountType) " +
                           "VALUES (N'" + account.UserName + "', N'" + account.PassWord + "', N'" + account.DisplayName + "', " + account.AccountType + ")";
            int result = DataProcesser.CapNhatDuLieu(query);
            return result > 0;
        }

        public bool DeleteAccount(string username)
        {
            string query = "DELETE FROM dbo.Account WHERE UserName = N'" + username + "'";
            int result = DataProcesser.CapNhatDuLieu(query);
            return result > 0;
        }

        public DataTable GetAllAccounts()
        {
            string query = "SELECT * FROM dbo.Account";
            return DataProcesser.DocBang(query);
        }

        public Account GetByUsername(string username)
        {
            string query = "SELECT * FROM dbo.Account WHERE UserName = '" + username + "'";
            DataTable result = DataProcesser.DocBang(query);
            if (result.Rows.Count == 0)
            {
                return null;
            }
            DataRow row = result.Rows[0];
            return new Account
            {
                UserName = row["UserName"].ToString(),
                PassWord = row["PassWord"].ToString(),
                DisplayName = row["DisplayName"].ToString(),
                AccountType = Convert.ToInt32(row["AccountType"])
            };
        }

        public bool Login(string username, string password)
        {
            string query = "SELECT * FROM dbo.Account WHERE UserName = '" + username + "' AND PassWord = '" + password + "'";
            DataTable result = DataProcesser.DocBang(query);
            return result.Rows.Count > 0;
        }

        public bool UpdateAccount(Account account)
        {
            string query = "UPDATE dbo.Account SET " +
                           "PassWord = N'" + account.PassWord + "', " +
                           "DisplayName = N'" + account.DisplayName + "', " +
                           "AccountType = " + account.AccountType + " " +
                           "WHERE UserName = N'" + account.UserName + "'";
            int result = DataProcesser.CapNhatDuLieu(query);
            return result > 0;
        }
    }
}
