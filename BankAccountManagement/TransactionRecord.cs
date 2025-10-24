using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace BankAccountManagement
{
    public class TransactionRecord
    {
        public string Type {  get; set; }
        public string Description {  get; set; }
        public decimal Amount {  get; set; }
        public DateTime DateTime {  get; set; }
    
        public TransactionRecord(string type, decimal amount,string description)
        {
            this.Type = type;
            this.Description = description;
            this.Amount = amount;
            DateTime = DateTime.Now;
        }
    }
}
