using System;

class Program
{
    static void Main()
    {
        BankAccount acc = new BankAccount("123456", 500);
        Console.WriteLine("Account number: " + acc.AccountNumber);

        acc.Deposit(300);
        acc.Withdraw(200);

        Console.WriteLine("Remaining Balance: " + acc.Balance);
    }
}
