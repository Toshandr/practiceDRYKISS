using System;
using System.Collections.Generic;

public class Car
{
    public string Type { get; set; }
    public int Wheels { get; set; }
    public string Engine { get; set; }

    public void Validate()
    {
        if (string.IsNullOrEmpty(Type) || Wheels <= 0 || string.IsNullOrEmpty(Engine))
            throw new InvalidOperationException("Car configuration is invalid");
        Console.WriteLine($"✓ Car validated: {Type}");
    }

    public void Initialize()
    {
        Console.WriteLine($"✓ Car initialized: {Type} with {Engine} engine");
    }
}

// Конфигурация для каждого типа автомобиля
public class CarConfiguration
{
    public string Type { get; set; }
    public int Wheels { get; set; }
    public string Engine { get; set; }
}

// Оптимизированная фабрика
public class CarFactory
{
    private readonly Dictionary<string, CarConfiguration> _configurations;

    public CarFactory()
    {
        _configurations = new Dictionary<string, CarConfiguration>
        {
            { "Sedan", new CarConfiguration { Type = "Sedan", Wheels = 4, Engine = "V6" } },
            { "SUV", new CarConfiguration { Type = "SUV", Wheels = 4, Engine = "V8" } },
            { "Truck", new CarConfiguration { Type = "Truck", Wheels = 6, Engine = "Diesel" } }
        };
    }

    // Единый метод создания с общей логикой инициализации
    private Car CreateCar(CarConfiguration config)
    {
        var car = new Car
        {
            Type = config.Type,
            Wheels = config.Wheels,
            Engine = config.Engine
        };

        car.Validate();
        car.Initialize();

        return car;
    }

    public Car CreateSedan() => CreateCar(_configurations["Sedan"]);
    public Car CreateSUV() => CreateCar(_configurations["SUV"]);
    public Car CreateTruck() => CreateCar(_configurations["Truck"]);

    // Бонус: универсальный метод для создания по типу
    public Car Create(string carType)
    {
        if (!_configurations.ContainsKey(carType))
            throw new ArgumentException($"Unknown car type: {carType}");

        return CreateCar(_configurations[carType]);
    }
}

// Альтернативный вариант с использованием делегатов
public class AdvancedCarFactory
{
    private readonly Dictionary<string, Func<Car>> _creators;

    public AdvancedCarFactory()
    {
        _creators = new Dictionary<string, Func<Car>>
        {
            { "Sedan", () => CreateCar("Sedan", 4, "V6") },
            { "SUV", () => CreateCar("SUV", 4, "V8") },
            { "Truck", () => CreateCar("Truck", 6, "Diesel") }
        };
    }

    private Car CreateCar(string type, int wheels, string engine)
    {
        var car = new Car { Type = type, Wheels = wheels, Engine = engine };
        car.Validate();
        car.Initialize();
        return car;
    }

    public Car CreateSedan() => _creators["Sedan"]();
    public Car CreateSUV() => _creators["SUV"]();
    public Car CreateTruck() => _creators["Truck"]();

    public Car Create(string carType)
    {
        if (!_creators.ContainsKey(carType))
            throw new ArgumentException($"Unknown car type: {carType}");

        return _creators[carType]();
    }
}

// Пример использования
class Program
{
    static void Main()
    {
        Console.WriteLine("=== Вариант 1: С конфигурациями ===\n");
        var factory1 = new CarFactory();

        var sedan = factory1.CreateSedan();
        var suv = factory1.CreateSUV();
        var truck = factory1.CreateTruck();

        Console.WriteLine("\n=== Вариант 2: С делегатами ===\n");
        var factory2 = new AdvancedCarFactory();

        var sedan2 = factory2.CreateSedan();
        var suv2 = factory2.CreateSUV();

        Console.WriteLine("\n=== Универсальный метод Create ===\n");
        var truck2 = factory2.Create("Truck");
        var sedan3 = factory1.Create("Sedan");
    }
}
