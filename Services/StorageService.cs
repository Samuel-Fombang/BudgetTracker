using System.Text.Json;
using BudgetTracker.Models;

namespace BudgetTracker.Services;

public class StorageService
{
    private readonly string _dataDirectory;

    public StorageService(string dataDirectory)
    {
        _dataDirectory = dataDirectory;
    }

    private string GetFilePath(DateTime date)
    {
        return Path.Combine(
            _dataDirectory,
            $"{date:yyyy-MM-dd}.json"
        );
    }

    public List<Transaction> LoadTransactions(DateTime date)
    {
        string filePath = GetFilePath(date);

        if (!File.Exists(filePath))
        {
            return new List<Transaction>();
        }

        try
        {
            string json = File.ReadAllText(filePath);

            return JsonSerializer.Deserialize<List<Transaction>>(json)
                   ?? new List<Transaction>();
        }
        catch
        {
            Console.WriteLine("Error reading JSON file.");

            return new List<Transaction>();
        }
    }

    public void SaveTransactions(
        DateTime date,
        List<Transaction> transactions)
    {
        string filePath = GetFilePath(date);

        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(
            transactions,
            options);

        File.WriteAllText(filePath, json);
    }

    public void AddTransaction(Transaction transaction)
    {
        List<Transaction> transactions =
            LoadTransactions(transaction.Date);

        transactions.Add(transaction);

        SaveTransactions(transaction.Date, transactions);
    }

    public bool RemoveTransaction(Guid id)
    {
        string[] files = Directory.GetFiles(
            _dataDirectory,
            "*.json");

        foreach (string file in files)
        {
            string json = File.ReadAllText(file);

            List<Transaction>? transactions =
                JsonSerializer.Deserialize<List<Transaction>>(json);

            if (transactions == null)
            {
                continue;
            }

            Transaction? transaction =
                transactions.FirstOrDefault(t => t.Id == id);

            if (transaction != null)
            {
                transactions.Remove(transaction);

                string updatedJson =
                    JsonSerializer.Serialize(
                        transactions,
                        new JsonSerializerOptions
                        {
                            WriteIndented = true
                        });

                File.WriteAllText(file, updatedJson);

                return true;
            }
        }

        return false;
    }

    public List<Transaction> GetTransactionsInRange(
        DateTime startDate,
        DateTime endDate)
    {
        List<Transaction> allTransactions = new();

        string[] files = Directory.GetFiles(
            _dataDirectory,
            "*.json");

        foreach (string file in files)
        {
            string fileName =
                Path.GetFileNameWithoutExtension(file);

            if (DateTime.TryParse(fileName, out DateTime fileDate))
            {
                if (fileDate >= startDate &&
                    fileDate <= endDate)
                {
                    string json = File.ReadAllText(file);

                    List<Transaction>? transactions =
                        JsonSerializer.Deserialize<List<Transaction>>(json);

                    if (transactions != null)
                    {
                        allTransactions.AddRange(transactions);
                    }
                }
            }
        }

        return allTransactions;
    }
}