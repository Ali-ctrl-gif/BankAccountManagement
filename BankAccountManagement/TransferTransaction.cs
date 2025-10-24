using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountManagement
{
    public class TransferTransaction : BaseAccount
    {
        public TransferTransaction(Account sourceAccount, Account targetAccount, decimal amount) : base(sourceAccount)
        {
            this.sourceAccount = sourceAccount;
            this.targetAccount = targetAccount;
            this.Amount = amount;
        }
        public override void execute()
        {
            if (Amount < 0)
            {
                Console.WriteLine("Mablagh Enteghal Bayad Mosbat Bashad");
                return;
            }
            if (sourceAccount.Balance < Amount)
            {
                Console.WriteLine("Mojoody hesab kafy Nist");
                return;
            }
            sourceAccount.Balance -= Amount;
            targetAccount.Balance += Amount;
            Console.WriteLine($"{Amount} Enteghal Dadeh Shod Az {sourceAccount.AccountNumber} Be {targetAccount.AccountNumber}");

            sourceAccount.transactions.Add(new TransactionRecord("Enteghal(Khoroog)", Amount, $" Be Hesab {targetAccount.AccountNumber}"));
           
            targetAccount.transactions.Add(new TransactionRecord("Enteghal(Vorood)", Amount, $"Az Hesab {sourceAccount.AccountNumber}"));

        }
    }
}
