using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public class User
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string Name { get; set; }
}

public class ValidationResult
{
    private List<string> _errors = new List<string>();

    public void AddError(string error) => _errors.Add(error);
    public bool IsValid => _errors.Count == 0;
    public List<string> Errors => _errors;
}

public class UserValidator
{
    private const string EmailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
    private const int MinPasswordLength = 8;
    private const int MinNameLength = 2;

    public ValidationResult ValidateUser(User user)
    {
        var result = new ValidationResult();

        if (!IsValidEmail(user?.Email))
            result.AddError("Email is invalid");

        if (!IsValidPassword(user?.Password))
            result.AddError($"Password must be at least {MinPasswordLength} characters");

        if (!IsValidName(user?.Name))
            result.AddError($"Name must be at least {MinNameLength} characters");

        return result;
    }

    private bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        return Regex.IsMatch(email, EmailPattern) && email.Length < 255;
    }

    private bool IsValidPassword(string password)
    {
        return !string.IsNullOrWhiteSpace(password) && password.Length >= MinPasswordLength;
    }

    private bool IsValidName(string name)
    {
        return !string.IsNullOrWhiteSpace(name) && name.Length >= MinNameLength;
    }
}

// Пример использования
class Program
{
    static void Main()
    {
        var validator = new UserValidator();

        var validUser = new User
        {
            Email = "user@example.com",
            Password = "SecurePass123",
            Name = "John Doe"
        };

        var invalidUser = new User
        {
            Email = "invalid-email",
            Password = "123",
            Name = "J"
        };

        Console.WriteLine("Валидный пользователь:");
        var result1 = validator.ValidateUser(validUser);
        Console.WriteLine($"Valid: {result1.IsValid}");

        Console.WriteLine("\nНевалидный пользователь:");
        var result2 = validator.ValidateUser(invalidUser);
        Console.WriteLine($"Valid: {result2.IsValid}");
        foreach (var error in result2.Errors)
            Console.WriteLine($"- {error}");
    }
}
