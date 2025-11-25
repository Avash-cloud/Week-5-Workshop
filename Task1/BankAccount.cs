public class BankAccount
{
    private string accountNumber;
    private double balance;

    public string AccountNumber => accountNumber;
    public double Balance => balance;

    public BankAccount(string accNo, double initialBalance)
    {
        accountNumber = accNo;
        if (initialBalance > 0)
            balance = initialBalance;
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine("Deposited: " + amount);
        }
    }

    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
            Console.WriteLine("Withdrawn: " + amount);
        }
    }
}
