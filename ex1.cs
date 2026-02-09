using System;

public class Calculator
{
    // Единая валидация для всех операций
    private void ValidateNumbers(double a, double b)
    {
        if (double.IsNaN(a) || double.IsNaN(b))
            throw new ArgumentException("Invalid number");
        if (double.IsInfinity(a) || double.IsInfinity(b))
            throw new ArgumentException("Number is infinity");
    }

    public double Add(double a, double b)
    {
        ValidateNumbers(a, b);
        return a + b;
    }

    public double Subtract(double a, double b)
    {
        ValidateNumbers(a, b);
        return a - b;
    }

    public double Multiply(double a, double b)
    {
        ValidateNumbers(a, b);
        return a * b;
    }

    public double Divide(double a, double b)
    {
        ValidateNumbers(a, b);
        if (b == 0)
            throw new ArgumentException("Division by zero");
        return a / b;
    }
}


