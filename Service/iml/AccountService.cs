using QuanLyCafe.DataBase.Repository;
using QuanLyCafe.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCafe.Service
{
    internal class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;
        public AccountService(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }
        public bool Login(string username, string password)
        {
            return _accountRepository.Login(username, password);
        }
        public Account GetAccountByUsername(string username)
        {
            return _accountRepository.GetByUsername(username);
        }

        public bool CreateAccount(Account account)
        {
            return _accountRepository.CreateAccount(account);
        }

        public DataTable GetAllAccounts()
        {
            return _accountRepository.GetAllAccounts();
        }

        public bool UpdateAccount(Account account)
        {
            return _accountRepository.UpdateAccount(account);
        }

        public bool DeleteAccount(string username)
        {
            return _accountRepository.DeleteAccount(username);
        }
    }
}
