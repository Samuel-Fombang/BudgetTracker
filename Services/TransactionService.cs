using BudgetTracker.Events;
using BudgetTracker.Models;

namespace BudgetTracker.Services;

public class TransactionService
{
    private readonly StorageService _storageService;

    public event EventHandler<TransactionAddedEventArgs>?
        TransactionAdded;

    public TransactionService(StorageService storageService)
    {
        _storageService = storageService;
    }

    public void AddTransaction(
        TransactionType type,
        string description,
        decimal amount)
    {
        Transaction transaction = new()
        {
            Id = Guid.NewGuid(),
            Timestamp = DateTime.Now,
            Type = type,
            Description = description,
            Amount = amount,
            Date = DateTime.Today
        };

        _storageService.AddTransaction(transaction);

        TransactionAdded?.Invoke(
            this,
            new TransactionAddedEventArgs(transaction));
    }

    public bool RemoveTransaction(Guid id)
    {
        return _storageService.RemoveTransaction(id);
    }

    public List<Transaction> GetTransactions(
        DateTime startDate,
        DateTime endDate)
    {
        return _storageService
            .GetTransactionsInRange(startDate, endDate);
    }
}