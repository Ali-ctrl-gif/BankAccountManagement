using BankAccountManagement;

User FUser = new User(1234,"Ali");
User SUser = new User(1239,"Reza");
User TUser = new User(1237,"Jamshid");

Account Faccount = new Account();
Faccount.AccountNumber = "01234";
Faccount.Balance = 12.500M;

Account Saccount = new Account();
Saccount.Balance = 10.000M;
Saccount.AccountNumber = "21548";


FUser.AddAccount(Faccount);
FUser.AddAccount(Saccount);

TransferTransaction trans = new TransferTransaction(Faccount, Saccount, 1.000M);
//trans.execute();
//trans.sourceAccount.ShowTransactions();
//trans.targetAccount.ShowTransactions();

//WithdrawTransaction withdraw = new WithdrawTransaction(Faccount,11.000M);
//withdraw.execute();

//Faccount.ShowTransactions();




TransferTransaction transfer = new TransferTransaction(Faccount,Saccount,1.000M);
//transfer.execute();