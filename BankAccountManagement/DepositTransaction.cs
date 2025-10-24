using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountManagement
{
    public class DepositTransaction:BaseAccount
    {

        public DepositTransaction(Account account,decimal amount):base()
        {
            this.account = account;
            this.Amount = amount;
        }
        public override void execute()
        {
            if (account.Balance < Amount)
            {
                Console.WriteLine("موجودی کافی نیست.");
                return;
            }
            account.Balance += Amount;
            Console.WriteLine($"{Amount} variz shod be hesab {account.AccountNumber}");

            account.transactions.Add(new TransactionRecord("Variz", Amount, "Variz Shod Be Hesab"));
        }
    }
}
