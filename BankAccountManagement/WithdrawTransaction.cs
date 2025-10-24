using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountManagement
{
    public class WithdrawTransaction:BaseAccount
    {

        public WithdrawTransaction(Account account,decimal amount) :base()
        {
            this.account = account;
            this.Amount = amount;
        }
        public override void execute()
        {
            account.Balance -= Amount;
            Console.WriteLine($"{Amount} bardasht shod az {account.AccountNumber}");

            account.transactions.Add(new TransactionRecord("Bardasht", Amount, "Bardasht shod az hesab"));
        }
    }
}
