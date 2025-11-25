namespace Workshop5;

public class BankAccount
{
    // Private fields
    private string accountNumber;
    private double balance;

    // Constructor
    public BankAccount(string accountNumber, double initialBalance)
    {
        this.accountNumber = accountNumber;

        if (initialBalance > 0)
            this.balance = initialBalance;
        else
            Console.WriteLine("Initial balance must be greater than 0.");
    }

    // Public property (read-only)
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Public property for balance (private set)
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
                balance = value;
            else
                Console.WriteLine("Balance must be greater than zero.");
        }
    }

    // Deposit method
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"Deposited: {amount}");
        }
        else
        {
            Console.WriteLine("Deposit amount must be greater than zero.");
        }
    }

    // Withdraw method
    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
            Console.WriteLine($"Withdrawn: {amount}");
        }
        else
        {
            Console.WriteLine("Invalid withdraw amount or insufficient balance.");
        }
    }
}