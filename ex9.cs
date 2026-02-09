using System;
using System.Collections.Generic;
using System.Linq;

public class Customer
{
    public int Id { get; set; }
    public string Email { get; set; }
}

public class OrderItem
{
    public int Id { get; set; }
    public decimal Price { get; set; }
}

public class Order
{
    public int Id { get; set; }
    public List<OrderItem> Items { get; set; }
    public Customer Customer { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; }
}

// Результат валидации
public class ValidationResult
{
    public bool IsValid { get; set; }
    public string ErrorMessage { get; set; }

    public static ValidationResult Success() => new ValidationResult { IsValid = true };
    public static ValidationResult Failure(string message) => new ValidationResult { IsValid = false, ErrorMessage = message };
}

// Упрощённая обработка заказов
public class OrderProcessor
{
    public void ProcessOrder(Order order)
    {
        var validation = ValidateOrder(order);

        if (!validation.IsValid)
        {
            HandleError(order.Id, validation.ErrorMessage);
            return;
        }

        // Основная логика обработки
        Console.WriteLine($"✓ Processing order {order.Id}");
        UpdateStatus(order.Id, "Processing");
        SendNotification($"Order {order.Id} is being processed");
    }

    // Единая валидация с простыми проверками
    private ValidationResult ValidateOrder(Order order)
    {
        if (order == null)
            return ValidationResult.Failure("Order is null");

        if (order.Items == null || order.Items.Count == 0)
            return ValidationResult.Failure("Order has no items");

        if (order.Customer == null || string.IsNullOrEmpty(order.Customer.Email))
            return ValidationResult.Failure("Customer email is missing");

        if (order.TotalAmount <= 0)
            return ValidationResult.Failure("Invalid order amount");

        return ValidationResult.Success();
    }

    // Единая обработка ошибок (DRY)
    private void HandleError(int orderId, string errorMessage)
    {
        SendNotification(errorMessage);
        UpdateStatus(orderId, "Failed");
        LogError($"Order {orderId}: {errorMessage}");
    }

    private void SendNotification(string message)
    {
        Console.WriteLine($"📧 Notification: {message}");
    }

    private void UpdateStatus(int orderId, string status)
    {
        Console.WriteLine($"📝 Order {orderId} status updated to: {status}");
    }

    private void LogError(string error)
    {
        Console.WriteLine($"❌ Error: {error}");
    }
}

// Альтернативный вариант с цепочкой валидаторов
public class ValidatorChain
{
    private List<Func<Order, ValidationResult>> _validators = new();

    public ValidatorChain AddValidator(Func<Order, ValidationResult> validator)
    {
        _validators.Add(validator);
        return this;
    }

    public ValidationResult Validate(Order order)
    {
        foreach (var validator in _validators)
        {
            var result = validator(order);
            if (!result.IsValid)
                return result;
        }
        return ValidationResult.Success();
    }
}

public class AdvancedOrderProcessor
{
    private readonly ValidatorChain _validators;

    public AdvancedOrderProcessor()
    {
        _validators = new ValidatorChain()
            .AddValidator(o => o == null ? ValidationResult.Failure("Order is null") : ValidationResult.Success())
            .AddValidator(o => (o.Items?.Count ?? 0) == 0 ? ValidationResult.Failure("Order has no items") : ValidationResult.Success())
            .AddValidator(o => string.IsNullOrEmpty(o.Customer?.Email) ? ValidationResult.Failure("Customer email is missing") : ValidationResult.Success())
            .AddValidator(o => o.TotalAmount <= 0 ? ValidationResult.Failure("Invalid order amount") : ValidationResult.Success());
    }

    public void ProcessOrder(Order order)
    {
        var validation = _validators.Validate(order);

        if (!validation.IsValid)
        {
            HandleError(order?.Id ?? 0, validation.ErrorMessage);
            return;
        }

        Console.WriteLine($"✓ Processing order {order.Id}");
        UpdateStatus(order.Id, "Processing");
        SendNotification($"Order {order.Id} is being processed");
    }

    private void HandleError(int orderId, string errorMessage)
    {
        SendNotification(errorMessage);
        if (orderId > 0)
            UpdateStatus(orderId, "Failed");
        LogError($"Order {orderId}: {errorMessage}");
    }

    private void SendNotification(string message) => Console.WriteLine($"📧 Notification: {message}");
    private void UpdateStatus(int orderId, string status) => Console.WriteLine($"📝 Order {orderId} status updated to: {status}");
    private void LogError(string error) => Console.WriteLine($"❌ Error: {error}");
}

// Пример использования
class Program
{
    static void Main()
    {
        Console.WriteLine("=== Вариант 1: Простая валидация ===\n");
        var processor1 = new OrderProcessor();

        var validOrder = new Order
        {
            Id = 1,
            Items = new List<OrderItem> { new OrderItem { Id = 1, Price = 100 } },
            Customer = new Customer { Id = 1, Email = "user@example.com" },
            TotalAmount = 100
        };

        processor1.ProcessOrder(validOrder);

        Console.WriteLine("\n--- Попытка с ошибками ---\n");
        processor1.ProcessOrder(new Order { Id = 2, Items = new List<OrderItem>() });
        processor1.ProcessOrder(new Order { Id = 3, Items = new List<OrderItem> { new OrderItem() }, Customer = new Customer() });
        processor1.ProcessOrder(new Order { Id = 4, Items = new List<OrderItem> { new OrderItem() }, Customer = new Customer { Email = "test@test.com" }, TotalAmount = -50 });

        Console.WriteLine("\n\n=== Вариант 2: Цепочка валидаторов ===\n");
        var processor2 = new AdvancedOrderProcessor();

        processor2.ProcessOrder(validOrder);
        Console.WriteLine();
        processor2.ProcessOrder(new Order { Id = 5, Items = new List<OrderItem>() });
    }
}
