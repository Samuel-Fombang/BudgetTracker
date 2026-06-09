using BudgetTracker.Models;
using BudgetTracker.Services;

string dataDirectory = "data";
string logDirectory = "logs";

Directory.CreateDirectory(dataDirectory);
Directory.CreateDirectory(logDirectory);

StorageService storageService =
    new(dataDirectory);

TransactionService transactionService =
    new(storageService);

LoggerService loggerService =
    new(logDirectory);

transactionService.TransactionAdded +=
    loggerService.OnTransactionAdded;

bool running = true;

while (running)
{
    Console.WriteLine("\n==== Budget Tracker ====");

    Console.WriteLine("1. Add Transaction");
    Console.WriteLine("2. Remove Transaction");
    Console.WriteLine("3. Generate Report");
    Console.WriteLine("4. Exit");

    Console.Write("Choose option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddTransaction();
            break;

        case "2":
            RemoveTransaction();
            break;

        case "3":
            GenerateReport();
            break;

        case "4":
            running = false;
            break;

        default:
            Console.WriteLine("Invalid option.");
            break;
    }
}

void AddTransaction()
{
    try
    {
        Console.Write("Type (income/expense): ");

        string? typeInput =
            Console.ReadLine()?.ToLower();

        TransactionType type =
            typeInput == "income"
            ? TransactionType.Income
            : TransactionType.Expense;

        Console.Write("Description: ");

        string description =
            Console.ReadLine() ?? "";

        Console.Write("Amount: ");

        decimal amount =
            decimal.Parse(Console.ReadLine() ?? "0");

        transactionService.AddTransaction(
            type,
            description,
            amount);

        Console.WriteLine("Transaction added.");
    }
    catch
    {
        Console.WriteLine("Invalid input.");
    }
}

void RemoveTransaction()
{
    try
    {
        Console.Write("Enter Transaction ID: ");

        Guid id =
            Guid.Parse(Console.ReadLine() ?? "");

        bool removed =
            transactionService.RemoveTransaction(id);

        Console.WriteLine(
            removed
            ? "Transaction removed."
            : "Transaction not found.");
    }
    catch
    {
        Console.WriteLine("Invalid ID.");
    }
}

void GenerateReport()
{
    try
    {
        Console.Write("Start Date (yyyy-mm-dd): ");

        DateTime startDate =
            DateTime.Parse(Console.ReadLine() ?? "");

        Console.Write("End Date (yyyy-mm-dd): ");

        DateTime endDate =
            DateTime.Parse(Console.ReadLine() ?? "");

        List<Transaction> transactions =
            transactionService.GetTransactions(
                startDate,
                endDate);

        decimal income =
            transactions
            .Where(t => t.Type == TransactionType.Income)
            .Sum(t => t.Amount);

        decimal expenses =
            transactions
            .Where(t => t.Type == TransactionType.Expense)
            .Sum(t => t.Amount);

        Console.WriteLine("\n===== REPORT =====");

        Console.WriteLine($"Income: {income}");

        Console.WriteLine($"Expenses: {expenses}");

        Console.WriteLine($"Balance: {income - expenses}");
    }
    catch
    {
        Console.WriteLine("Invalid date.");
    }
}