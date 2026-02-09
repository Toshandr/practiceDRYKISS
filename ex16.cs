using System;
using System.Collections.Generic;
using System.Linq;

// Модели данных
public class User
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
}

public class OrderItem
{
    public string Name { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}

public class Order
{
    public int Id { get; set; }
    public List<OrderItem> Items { get; set; } = new();
    public decimal Total { get; set; }
    public DateTime Date { get; set; }
}

// Результат отправки уведомления
public class NotificationResult
{
    public bool Success { get; set; }
    public string Message { get; set; }

    public static NotificationResult Ok() => new NotificationResult { Success = true };
    public static NotificationResult Fail(string message) => new NotificationResult { Success = false, Message = message };
}

// Шаблон уведомления
public class NotificationTemplate
{
    public string Type { get; set; }
    public string Subject { get; set; }
    public string Body { get; set; }
}

// Простая система уведомлений
public class NotificationService
{
    private readonly Dictionary<string, NotificationTemplate> _templates;
    private readonly List<(string type, int userId, bool success, string error)> _log = new();

    public NotificationService()
    {
        _templates = new Dictionary<string, NotificationTemplate>
        {
            {
                "welcome",
                new NotificationTemplate
                {
                    Type = "welcome",
                    Subject = "Добро пожаловать!",
                    Body = "Добро пожаловать в нашу систему!\nВаш логин: {email}\nДата регистрации: {date}"
                }
            },
            {
                "password_reset",
                new NotificationTemplate
                {
                    Type = "password_reset",
                    Subject = "Восстановление пароля",
                    Body = "Для восстановления пароля перейдите по ссылке:\n{link}\nСсылка действительна 24 часа."
                }
            },
            {
                "order_confirmation",
                new NotificationTemplate
                {
                    Type = "order_confirmation",
                    Subject = "Подтверждение заказа {orderId}",
                    Body = "Заказ {orderId} успешно оформлен!\nСумма: {total}\nДата: {date}\nСостав:\n{items}"
                }
            }
        };
    }

    // Единая точка отправки уведомлений
    private NotificationResult SendNotification(User user, string templateType, Dictionary<string, object> parameters)
    {
        // Валидация email
        if (!IsValidEmail(user?.Email))
        {
            LogNotification(templateType, user?.Id ?? 0, false, "Invalid email");
            return NotificationResult.Fail("Invalid email");
        }

        // Получить шаблон
        if (!_templates.ContainsKey(templateType))
        {
            LogNotification(templateType, user.Id, false, "Template not found");
            return NotificationResult.Fail("Template not found");
        }

        var template = _templates[templateType];

        // Заполнить шаблон
        var subject = FillTemplate(template.Subject, parameters);
        var body = FillTemplate(template.Body, parameters);

        // Отправить
        SendEmail(user.Email, subject, body);
        LogNotification(templateType, user.Id, true);

        return NotificationResult.Ok();
    }

    // Публичные методы для отправки уведомлений
    public NotificationResult SendWelcome(User user)
    {
        var parameters = new Dictionary<string, object>
        {
            { "email", user.Email },
            { "firstName", user.FirstName },
            { "date", DateTime.Now.ToString("dd.MM.yyyy") }
        };

        return SendNotification(user, "welcome", parameters);
    }

    public NotificationResult SendPasswordReset(User user, string resetToken)
    {
        var parameters = new Dictionary<string, object>
        {
            { "link", $"https://example.com/reset?token={resetToken}" }
        };

        return SendNotification(user, "password_reset", parameters);
    }

    public NotificationResult SendOrderConfirmation(User user, Order order)
    {
        var itemsText = string.Join("\n", order.Items.Select(i => $"- {i.Name}: {i.Quantity} x {i.Price:C}"));

        var parameters = new Dictionary<string, object>
        {
            { "orderId", order.Id },
            { "total", order.Total.ToString("C") },
            { "date", order.Date.ToString("dd.MM.yyyy HH:mm") },
            { "items", itemsText }
        };

        return SendNotification(user, "order_confirmation", parameters);
    }

    // Вспомогательные методы
    private bool IsValidEmail(string email)
    {
        return !string.IsNullOrEmpty(email) && email.Contains("@");
    }

    private string FillTemplate(string template, Dictionary<string, object> parameters)
    {
        var result = template;
        foreach (var param in parameters)
        {
            result = result.Replace($"{{{param.Key}}}", param.Value?.ToString() ?? "");
        }
        return result;
    }

    private void SendEmail(string to, string subject, string body)
    {
        Console.WriteLine($"📧 Email sent to {to}");
        Console.WriteLine($"   Subject: {subject}");
        Console.WriteLine($"   Body: {body.Substring(0, Math.Min(50, body.Length))}...");
    }

    private void LogNotification(string type, int userId, bool success, string error = null)
    {
        _log.Add((type, userId, success, error));
        var status = success ? "✓" : "✗";
        var message = error != null ? $" ({error})" : "";
        Console.WriteLine($"{status} Notification logged: {type} for user {userId}{message}");
    }

    public void PrintLog()
    {
        Console.WriteLine("\n=== Notification Log ===");
        foreach (var entry in _log)
        {
            var status = entry.success ? "SUCCESS" : "FAILED";
            var error = entry.error != null ? $" - {entry.error}" : "";
            Console.WriteLine($"{entry.type} (user {entry.userId}): {status}{error}");
        }
    }
}

// Альтернативный вариант с использованием делегатов
public class AdvancedNotificationService
{
    private readonly Dictionary<string, Func<User, Dictionary<string, object>, (string subject, string body)>> _formatters;
    private readonly List<(string type, int userId, bool success)> _log = new();

    public AdvancedNotificationService()
    {
        _formatters = new Dictionary<string, Func<User, Dictionary<string, object>, (string, string)>>
        {
            {
                "welcome",
                (user, @params) => (
                    "Добро пожаловать!",
                    $"Добро пожаловать в нашу систему!\nВаш логин: {@params["email"]}\nДата регистрации: {@params["date"]}"
                )
            },
            {
                "password_reset",
                (user, @params) => (
                    "Восстановление пароля",
                    $"Для восстановления пароля перейдите по ссылке:\n{@params["link"]}\nСсылка действительна 24 часа."
                )
            },
            {
                "order_confirmation",
                (user, @params) => (
                    $"Подтверждение заказа {@params["orderId"]}",
                    $"Заказ {@params["orderId"]} успешно оформлен!\nСумма: {@params["total"]}\nДата: {@params["date"]}\nСостав:\n{@params["items"]}"
                )
            }
        };
    }

    private NotificationResult Send(User user, string type, Dictionary<string, object> parameters)
    {
        if (!IsValidEmail(user?.Email))
            return NotificationResult.Fail("Invalid email");

        if (!_formatters.ContainsKey(type))
            return NotificationResult.Fail("Unknown notification type");

        var (subject, body) = _formatters[type](user, parameters);
        SendEmail(user.Email, subject, body);
        _log.Add((type, user.Id, true));

        return NotificationResult.Ok();
    }

    public NotificationResult SendWelcome(User user)
    {
        return Send(user, "welcome", new Dictionary<string, object>
        {
            { "email", user.Email },
            { "date", DateTime.Now.ToString("dd.MM.yyyy") }
        });
    }

    public NotificationResult SendPasswordReset(User user, string resetToken)
    {
        return Send(user, "password_reset", new Dictionary<string, object>
        {
            { "link", $"https://example.com/reset?token={resetToken}" }
        });
    }

    public NotificationResult SendOrderConfirmation(User user, Order order)
    {
        var itemsText = string.Join("\n", order.Items.Select(i => $"- {i.Name}: {i.Quantity} x {i.Price:C}"));

        return Send(user, "order_confirmation", new Dictionary<string, object>
        {
            { "orderId", order.Id },
            { "total", order.Total.ToString("C") },
            { "date", order.Date.ToString("dd.MM.yyyy HH:mm") },
            { "items", itemsText }
        });
    }

    private bool IsValidEmail(string email) => !string.IsNullOrEmpty(email) && email.Contains("@");

    private void SendEmail(string to, string subject, string body)
    {
        Console.WriteLine($"📧 Email sent to {to}");
        Console.WriteLine($"   Subject: {subject}");
        Console.WriteLine($"   Body: {body.Substring(0, Math.Min(50, body.Length))}...");
    }
}

// Пример использования
class Program
{
    static void Main()
    {
        var user = new User
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com"
        };

        var order = new Order
        {
            Id = 101,
            Total = 1500,
            Date = DateTime.Now,
            Items = new List<OrderItem>
            {
                new OrderItem { Name = "Laptop", Quantity = 1, Price = 1000 },
                new OrderItem { Name = "Mouse", Quantity = 1, Price = 50 }
            }
        };

        Console.WriteLine("=== Вариант 1: NotificationService с шаблонами ===\n");
        var service1 = new NotificationService();

        service1.SendWelcome(user);
        Console.WriteLine();
        service1.SendPasswordReset(user, "token123abc");
        Console.WriteLine();
        service1.SendOrderConfirmation(user, order);

        service1.PrintLog();

        Console.WriteLine("\n\n=== Вариант 2: AdvancedNotificationService с делегатами ===\n");
        var service2 = new AdvancedNotificationService();

        service2.SendWelcome(user);
        Console.WriteLine();
        service2.SendPasswordReset(user, "token456def");
        Console.WriteLine();
        service2.SendOrderConfirmation(user, order);

        Console.WriteLine("\n\n=== Обработка ошибок ===\n");
        var invalidUser = new User { Id = 2, Email = "invalid-email" };
        var result = service1.SendWelcome(invalidUser);
        Console.WriteLine($"Result: {result.Success} - {result.Message}");
    }
}
