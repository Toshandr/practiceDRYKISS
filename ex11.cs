using System;
using System.Collections.Generic;

public class UserInput
{
    public string Data { get; set; }
    public string Type { get; set; }
    public int? Value { get; set; }
    public string Name { get; set; }
}

// Вариант 1: Простая валидация с ранним выходом
public class SimpleValidator
{
    public bool Validate(UserInput input)
    {
        if (input == null)
            return false;

        if (string.IsNullOrEmpty(input.Data))
            return false;

        if (input.Type != "A" && input.Type != "B")
            return false;

        if (!input.Value.HasValue)
            return false;

        if (input.Value.Value < 0 || input.Value.Value > 100)
            return false;

        if (string.IsNullOrEmpty(input.Name))
            return false;

        if (input.Name.Length < 3 || input.Name.Length > 50)
            return false;

        return true;
    }
}

// Вариант 2: С методами-проверками
public class ReadableValidator
{
    public bool Validate(UserInput input)
    {
        return IsInputValid(input)
            && IsDataValid(input.Data)
            && IsTypeValid(input.Type)
            && IsValueValid(input.Value)
            && IsNameValid(input.Name);
    }

    private bool IsInputValid(UserInput input) => input != null;
    private bool IsDataValid(string data) => !string.IsNullOrEmpty(data);
    private bool IsTypeValid(string type) => type == "A" || type == "B";
    private bool IsValueValid(int? value) => value.HasValue && value.Value >= 0 && value.Value <= 100;
    private bool IsNameValid(string name) => !string.IsNullOrEmpty(name) && name.Length >= 3 && name.Length <= 50;
}

// Вариант 3: С результатом валидации
public class ValidationError
{
    public string Field { get; set; }
    public string Message { get; set; }
}

public class ValidationResult
{
    public bool IsValid { get; set; }
    public List<ValidationError> Errors { get; set; } = new();

    public static ValidationResult Success() => new ValidationResult { IsValid = true };
    public static ValidationResult Failure(string field, string message)
    {
        var result = new ValidationResult { IsValid = false };
        result.Errors.Add(new ValidationError { Field = field, Message = message });
        return result;
    }

    public void AddError(string field, string message)
    {
        IsValid = false;
        Errors.Add(new ValidationError { Field = field, Message = message });
    }
}

public class DetailedValidator
{
    public ValidationResult Validate(UserInput input)
    {
        var result = ValidationResult.Success();

        if (input == null)
            return ValidationResult.Failure("input", "Input cannot be null");

        if (string.IsNullOrEmpty(input.Data))
            result.AddError("data", "Data cannot be empty");

        if (input.Type != "A" && input.Type != "B")
            result.AddError("type", "Type must be 'A' or 'B'");

        if (!input.Value.HasValue)
            result.AddError("value", "Value is required");
        else if (input.Value.Value < 0 || input.Value.Value > 100)
            result.AddError("value", "Value must be between 0 and 100");

        if (string.IsNullOrEmpty(input.Name))
            result.AddError("name", "Name cannot be empty");
        else if (input.Name.Length < 3 || input.Name.Length > 50)
            result.AddError("name", "Name must be between 3 and 50 characters");

        return result;
    }
}

// Вариант 4: С использованием делегатов (функциональный подход)
public class FunctionalValidator
{
    private List<(string field, Func<UserInput, bool> check, string message)> _rules;

    public FunctionalValidator()
    {
        _rules = new List<(string, Func<UserInput, bool>, string)>
        {
            ("input", i => i != null, "Input cannot be null"),
            ("data", i => !string.IsNullOrEmpty(i.Data), "Data cannot be empty"),
            ("type", i => i.Type == "A" || i.Type == "B", "Type must be 'A' or 'B'"),
            ("value", i => i.Value.HasValue, "Value is required"),
            ("value", i => i.Value.HasValue && i.Value.Value >= 0 && i.Value.Value <= 100, "Value must be between 0 and 100"),
            ("name", i => !string.IsNullOrEmpty(i.Name), "Name cannot be empty"),
            ("name", i => !string.IsNullOrEmpty(i.Name) && i.Name.Length >= 3 && i.Name.Length <= 50, "Name must be between 3 and 50 characters")
        };
    }

    public ValidationResult Validate(UserInput input)
    {
        var result = ValidationResult.Success();

        foreach (var (field, check, message) in _rules)
        {
            if (!check(input))
                result.AddError(field, message);
        }

        return result;
    }
}

// Пример использования
class Program
{
    static void Main()
    {
        var validInput = new UserInput
        {
            Data = "test data",
            Type = "A",
            Value = 50,
            Name = "John"
        };

        var invalidInput = new UserInput
        {
            Data = "",
            Type = "C",
            Value = 150,
            Name = "Jo"
        };

        Console.WriteLine("=== Вариант 1: Простая валидация ===\n");
        var validator1 = new SimpleValidator();
        Console.WriteLine($"Valid input: {validator1.Validate(validInput)}");
        Console.WriteLine($"Invalid input: {validator1.Validate(invalidInput)}");

        Console.WriteLine("\n=== Вариант 2: Читаемая валидация ===\n");
        var validator2 = new ReadableValidator();
        Console.WriteLine($"Valid input: {validator2.Validate(validInput)}");
        Console.WriteLine($"Invalid input: {validator2.Validate(invalidInput)}");

        Console.WriteLine("\n=== Вариант 3: Детальная валидация ===\n");
        var validator3 = new DetailedValidator();
        var result3 = validator3.Validate(invalidInput);
        Console.WriteLine($"Valid: {result3.IsValid}");
        foreach (var error in result3.Errors)
            Console.WriteLine($"  - {error.Field}: {error.Message}");

        Console.WriteLine("\n=== Вариант 4: Функциональная валидация ===\n");
        var validator4 = new FunctionalValidator();
        var result4 = validator4.Validate(invalidInput);
        Console.WriteLine($"Valid: {result4.IsValid}");
        foreach (var error in result4.Errors)
            Console.WriteLine($"  - {error.Field}: {error.Message}");

        Console.WriteLine("\n=== Проверка валидного ввода ===\n");
        var result5 = validator4.Validate(validInput);
        Console.WriteLine($"Valid: {result5.IsValid}");
        if (result5.IsValid)
            Console.WriteLine("✓ All checks passed!");
    }
}
