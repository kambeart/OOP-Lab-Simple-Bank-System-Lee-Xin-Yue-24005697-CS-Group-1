using System;
using System.Collections.Generic;

//  QUESTION 1: BankAccount Class

class BankAccount
{
    public string AccountNumber { get; set; }
    public string AccountHolderName { get; set; }
    public string AccountType { get; set; }
    public double Balance { get; set; }

    // Constructor to initialise all attributes
    public BankAccount(string accountNumber, string accountHolderName, string accountType, double balance)
    {
        AccountNumber = accountNumber;
        AccountHolderName = accountHolderName;
        AccountType = accountType;
        Balance = balance;
    }

    public void DisplayAccountInfo()
    {
        Console.WriteLine("--- Account Information ---");
        Console.WriteLine($"Account Number  : {AccountNumber}");
        Console.WriteLine($"Account Holder  : {AccountHolderName}");
        Console.WriteLine($"Account Type    : {AccountType}");
        Console.WriteLine($"Balance         : RM {Balance:F2}");
    }
}

//  QUESTION 2: Customer Class


class Customer
{
    // Private attributes
    private string customerID;
    private string customerName;
    private string phoneNumber;

    // Getters and setters
    public string CustomerID
    {
        get { return customerID; }
        set { customerID = value; }
    }

    public string CustomerName
    {
        get { return customerName; }
        set { customerName = value; }
    }

    public string PhoneNumber
    {
        get { return phoneNumber; }
        set { phoneNumber = value; }
    }

    // Constructor
    public Customer(string customerID, string customerName, string phoneNumber)
    {
        this.customerID = customerID;
        this.customerName = customerName;
        this.phoneNumber = phoneNumber;
    }

    public void DisplayCustomerInfo()
    {
        Console.WriteLine("--- Customer Information ---");
        Console.WriteLine($"Customer ID     : {customerID}");
        Console.WriteLine($"Customer Name   : {customerName}");
        Console.WriteLine($"Phone Number    : {phoneNumber}");
    }
}

//  QUESTION 3: Transaction Class

class Transaction
{
    public string AccountNumber { get; set; }
    public string TransactionType { get; set; }   // "Deposit" or "Withdraw"
    public double Amount { get; set; }
    public double NewBalance { get; set; }

    // Keep a log of all transactions
    private static List<string> transactionLog = new List<string>();

    // Constructor
    public Transaction(string accountNumber, string transactionType, double amount, double newBalance)
    {
        AccountNumber = accountNumber;
        TransactionType = transactionType;
        Amount = amount;
        NewBalance = newBalance;
    }

    // Deposit money into the account
    public static Transaction Deposit(BankAccount account, double amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Deposit amount must be greater than 0.");

        account.Balance += amount;
        Transaction t = new Transaction(account.AccountNumber, "Deposit", amount, account.Balance);
        transactionLog.Add($"[Deposit]  RM {amount:F2} → New Balance: RM {account.Balance:F2}");
        return t;
    }

    // Withdraw money from the account
    public static Transaction Withdraw(BankAccount account, double amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Withdrawal amount must be greater than 0.");
        if (amount > account.Balance)
            throw new InvalidOperationException("Insufficient balance.");

        account.Balance -= amount;
        Transaction t = new Transaction(account.AccountNumber, "Withdraw", amount, account.Balance);
        transactionLog.Add($"[Withdraw] RM {amount:F2} → New Balance: RM {account.Balance:F2}");
        return t;
    }

    public void DisplayTransactionInfo()
    {
        Console.WriteLine("--- Transaction Details ---");
        Console.WriteLine($"Account Number  : {AccountNumber}");
        Console.WriteLine($"Transaction Type: {TransactionType}");
        Console.WriteLine($"Amount          : RM {Amount:F2}");
        Console.WriteLine($"New Balance     : RM {NewBalance:F2}");
    }

    // Print the full transaction history
    public static void DisplayTransactionHistory()
    {
        Console.WriteLine("--- Transaction History ---");
        for (int i = 0; i < transactionLog.Count; i++)
            Console.WriteLine($"  {i + 1}. {transactionLog[i]}");
    }
}

//  QUESTION 4: Main Program

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("========== Simple Banking System ==========\n");

        // 1. Create a Customer object
        Customer customer = new Customer("C001", "Ahmad Shing", "012-3456789");

        // 2. Create a BankAccount object
        BankAccount account = new BankAccount("ACC-20251", "Ahmad Shing", "Savings", 1000.00);

        // 3. Perform a deposit
        Transaction deposit = Transaction.Deposit(account, 500.00);

        // 3. Perform a withdrawal
        Transaction withdrawal = Transaction.Withdraw(account, 200.00);

        // 4. Display all information
        Console.WriteLine();
        customer.DisplayCustomerInfo();

        Console.WriteLine();
        account.DisplayAccountInfo();

        Console.WriteLine();
        deposit.DisplayTransactionInfo();

        Console.WriteLine();
        withdrawal.DisplayTransactionInfo();

        Console.WriteLine();
        Transaction.DisplayTransactionHistory();

        Console.WriteLine("\n===========================================");
    }
}