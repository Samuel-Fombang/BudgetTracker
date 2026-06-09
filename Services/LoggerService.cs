using BudgetTracker.Events;

namespace BudgetTracker.Services;

public class LoggerService
{
    private readonly string _logFilePath;

    public LoggerService(string logDirectory)
    {
        _logFilePath = Path.Combine(
            logDirectory,
            "transactions.log");
    }

    public void OnTransactionAdded(
        object? sender,
        TransactionAddedEventArgs e)
    {
        string logMessage =
            $"{DateTime.Now} | " +
            $"{e.Transaction.Type} | " +
            $"{e.Transaction.Description} | " +
            $"{e.Transaction.Amount}";

        File.AppendAllText(
            _logFilePath,
            logMessage + Environment.NewLine);
    }
}