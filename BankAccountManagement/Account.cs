using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace BankAccountManagement
{
    public class Account
    {
        public List<TransactionRecord> transactions;
        public string AccountNumber { get; set; }
        //public decimal sourceAccount {  get; set; }
        //public decimal targetAccount { get; set; } khodesh hesabe niazi be hesabmabda,maghsad ndrre
        
        public Account()
        {
            transactions = new List<TransactionRecord>();
        }
        
        public decimal Balance {  get; set; }

        public void ShowTransactions()
        {
            Console.WriteLine($"___Gardesh Hesab {AccountNumber}");
            if( transactions.Count == 0)
            {
                Console.WriteLine("Hich Taraconeshy sabt nashodeh ast.");
                return;
            }
            foreach (var item in transactions)
            {
                Console.WriteLine($"{item.DateTime} | {item.Type} | Amount : {item.Amount} | Description : {item.Description}");
            }
        }
    }
}
