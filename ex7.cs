using System;
using System.Collections.Generic;

// Модель транзакции
public class Transaction
{
    public decimal Amount { get; set; }
    public string From { get; set; }
    public string To { get; set; }
    public DateTime Timestamp { get; set; }
    public string Status { get; set; }
}

// Упрощённое логирование
public class TransactionLogger
{
    private List<string> _logs = new List<string>();

    public void LogTransaction(decimal amount, string from, string to, string status = "УСПЕШНО")
    {
        var transaction = new Transaction
        {
            Amount = amount,
            From = from,
            To = to,
            Timestamp = DateTime.Now,
            Status = status
        };

        LogTransaction(transaction);
    }

    public void LogTransaction(Transaction transaction)
    {
        var logEntry = FormatLog(transaction);
        WriteToLog(logEntry);
    }

    private string FormatLog(Transaction transaction)
    {
        return $"[{transaction.Timestamp:HH:mm:ss}] Транзакция: {transaction.Amount:C} от \"{transaction.From}\" к \"{transaction.To}\" - {transaction.Status}";
    }

    private void WriteToLog(string message)
    {
        _logs.Add(message);
        Console.WriteLine(message);
    }

    public void PrintAllLogs()
    {
        Console.WriteLine("\n=== История логов ===");
        foreach (var log in _logs)
            Console.WriteLine(log);
    }
}

// Альтернативный вариант с интерполяцией строк
public class SimpleTransactionLogger
{
    private List<string> _logs = new List<string>();

    public void LogTransaction(decimal amount, string from, string to, string status = "УСПЕШНО")
    {
        var timestamp = DateTime.Now.ToString("HH:mm:ss");
        var logEntry = $"[{timestamp}] Транзакция: {amount:C} от \"{from}\" к \"{to}\" - {status}";
        WriteToLog(logEntry);
    }

    private void WriteToLog(string message)
    {
        _logs.Add(message);
        Console.WriteLine(message);
    }

    public void PrintAllLogs()
    {
        Console.WriteLine("\n=== История логов ===");
        foreach (var log in _logs)
            Console.WriteLine(log);
    }
}

// Пример использования
class Program
{
    static void Main()
    {
        Console.WriteLine("=== Вариант 1: С моделью Transaction ===\n");
        var logger1 = new TransactionLogger();

        logger1.LogTransaction(1500.50m, "Alice", "Bob");
        logger1.LogTransaction(250m, "Charlie", "Diana");
        logger1.LogTransaction(5000m, "Eve", "Frank", "ОШИБКА");

        logger1.PrintAllLogs();

        Console.WriteLine("\n\n=== Вариант 2: Простой вариант ===\n");
        var logger2 = new SimpleTransactionLogger();

        logger2.LogTransaction(1500.50m, "Alice", "Bob");
        logger2.LogTransaction(250m, "Charlie", "Diana");
        logger2.LogTransaction(5000m, "Eve", "Frank", "ОШИБКА");

        logger2.PrintAllLogs();
    }
}
