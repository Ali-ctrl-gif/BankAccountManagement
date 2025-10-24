using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountManagement
{
    public class User
    {
        List<Account> accounts;
        public int Id { get; set; }
        public string Name { get; set; }

        public User(int id,string name)
        {
            this.Id = id;
            this.Name = name;
            accounts = new List<Account>();
        }
        public void AddAccount(Account account)
        {
            accounts.Add(account);
        }
        public void RemoveAccount(Account account)
        {
            accounts.Remove(account);
        }
        public Account GetAccount(string AccountNumber)
        {
            return accounts.FirstOrDefault(x => x.AccountNumber == AccountNumber);
        } 
    }
}
