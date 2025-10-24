using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountManagement
{
    public class BaseAccount
    {
        public Account account {  get; set; }
        public decimal Amount {  get; set; }
        public Account sourceAccount {  get; set; }
        public Account targetAccount {  get; set; }

        public BaseAccount() { }
        public BaseAccount(Account sourceAccount)
        {
            this.sourceAccount = sourceAccount;
        }
        public virtual void execute() { }
    }
}
