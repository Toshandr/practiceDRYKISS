using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

// Модели данных
public class SalesItem
{
    public string Product { get; set; }
    public int Quantity { get; set; }
    public decimal Total { get; set; }
}

public class InventoryItem
{
    public string Name { get; set; }
    public int Quantity { get; set; }
    public string Location { get; set; }
}

// Отчёт
public class Report
{
    private List<string> _sections = new();

    public void AddSection(string content)
    {
        _sections.Add(content);
    }

    public void AddSeparator(char separator = '=', int length = 50)
    {
        _sections.Add(new string(separator, length));
    }

    public override string ToString()
    {
        return string.Join("\n", _sections);
    }
}

// Простой строитель отчётов
public class ReportBuilder
{
    private Report _report;
    private List<string> _headerLines = new();
    private List<string> _dataLines = new();
    private List<string> _footerLines = new();

    public ReportBuilder()
    {
        _report = new Report();
    }

    // Добавить заголовок
    public ReportBuilder AddHeader(string title)
    {
        _headerLines.Add(title);
        return this;
    }

    // Добавить информацию в заголовок
    public ReportBuilder AddHeaderInfo(string label, object value)
    {
        _headerLines.Add($"{label}: {value}");
        return this;
    }

    // Добавить строку данных
    public ReportBuilder AddDataLine(string line)
    {
        _dataLines.Add(line);
        return this;
    }

    // Добавить несколько строк данных
    public ReportBuilder AddDataLines(IEnumerable<string> lines)
    {
        _dataLines.AddRange(lines);
        return this;
    }

    // Добавить итоговую информацию
    public ReportBuilder AddFooter(string label, object value)
    {
        _footerLines.Add($"{label}: {value}");
        return this;
    }

    // Построить отчёт
    public Report Build()
    {
        // Заголовок
        foreach (var line in _headerLines)
            _report.AddSection(line);

        if (_headerLines.Count > 0)
            _report.AddSeparator();

        // Данные
        foreach (var line in _dataLines)
            _report.AddSection(line);

        // Подвал
        if (_footerLines.Count > 0)
        {
            _report.AddSeparator();
            foreach (var line in _footerLines)
                _report.AddSection(line);
        }

        return _report;
    }

    // Очистить для нового отчёта
    public ReportBuilder Clear()
    {
        _report = new Report();
        _headerLines.Clear();
        _dataLines.Clear();
        _footerLines.Clear();
        return this;
    }
}

// Специализированные строители (опционально)
public class SalesReportBuilder
{
    private ReportBuilder _builder;

    public SalesReportBuilder()
    {
        _builder = new ReportBuilder();
    }

    public SalesReportBuilder WithPeriod(DateTime start, DateTime end)
    {
        _builder.AddHeader("Отчет о продажах");
        _builder.AddHeaderInfo("Период", $"{start:dd.MM.yyyy} - {end:dd.MM.yyyy}");
        _builder.AddHeaderInfo("Сгенерировано", DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
        return this;
    }

    public SalesReportBuilder WithData(IEnumerable<SalesItem> items)
    {
        var lines = items.Select(item => $"{item.Product}: {item.Quantity} шт., {item.Total:C}");
        _builder.AddDataLines(lines);
        return this;
    }

    public SalesReportBuilder WithTotal(IEnumerable<SalesItem> items)
    {
        var total = items.Sum(i => i.Total);
        _builder.AddFooter("Итого", total.ToString("C"));
        return this;
    }

    public Report Build()
    {
        return _builder.Build();
    }
}

public class InventoryReportBuilder
{
    private ReportBuilder _builder;

    public InventoryReportBuilder()
    {
        _builder = new ReportBuilder();
    }

    public InventoryReportBuilder WithHeader()
    {
        _builder.AddHeader("Отчет по остаткам");
        _builder.AddHeaderInfo("На дату", DateTime.Now.ToString("dd.MM.yyyy"));
        _builder.AddHeaderInfo("Сгенерировано", DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
        return this;
    }

    public InventoryReportBuilder WithData(IEnumerable<InventoryItem> items)
    {
        var lines = items.Select(item => $"{item.Name}: {item.Quantity} шт., {item.Location}");
        _builder.AddDataLines(lines);
        return this;
    }

    public InventoryReportBuilder WithTotal(IEnumerable<InventoryItem> items)
    {
        _builder.AddFooter("Всего позиций", items.Count());
        return this;
    }

    public Report Build()
    {
        return _builder.Build();
    }
}

// Вспомогательные методы для получения данных
public static class DataProvider
{
    public static List<SalesItem> GetSalesData(DateTime start, DateTime end)
    {
        return new List<SalesItem>
        {
            new SalesItem { Product = "Laptop", Quantity = 5, Total = 5000 },
            new SalesItem { Product = "Mouse", Quantity = 20, Total = 500 },
            new SalesItem { Product = "Keyboard", Quantity = 15, Total = 1200 }
        };
    }

    public static List<InventoryItem> GetInventoryData()
    {
        return new List<InventoryItem>
        {
            new InventoryItem { Name = "Laptop", Quantity = 10, Location = "Warehouse A" },
            new InventoryItem { Name = "Mouse", Quantity = 50, Location = "Warehouse B" },
            new InventoryItem { Name = "Keyboard", Quantity = 30, Location = "Warehouse A" },
            new InventoryItem { Name = "Monitor", Quantity = 8, Location = "Warehouse C" }
        };
    }
}

// Пример использования
class Program
{
    static void Main()
    {
        Console.WriteLine("=== Вариант 1: Базовый ReportBuilder ===\n");
        var builder1 = new ReportBuilder()
            .AddHeader("Отчет о продажах")
            .AddHeaderInfo("Период", "01.01.2024 - 31.01.2024")
            .AddHeaderInfo("Сгенерировано", DateTime.Now.ToString("dd.MM.yyyy HH:mm"))
            .AddDataLine("Laptop: 5 шт., 5000 руб.")
            .AddDataLine("Mouse: 20 шт., 500 руб.")
            .AddDataLine("Keyboard: 15 шт., 1200 руб.")
            .AddFooter("Итого", "6700 руб.");

        var report1 = builder1.Build();
        Console.WriteLine(report1);

        Console.WriteLine("\n\n=== Вариант 2: SalesReportBuilder ===\n");
        var salesData = DataProvider.GetSalesData(DateTime.Now.AddMonths(-1), DateTime.Now);
        var report2 = new SalesReportBuilder()
            .WithPeriod(DateTime.Now.AddMonths(-1), DateTime.Now)
            .WithData(salesData)
            .WithTotal(salesData)
            .Build();

        Console.WriteLine(report2);

        Console.WriteLine("\n\n=== Вариант 3: InventoryReportBuilder ===\n");
        var inventoryData = DataProvider.GetInventoryData();
        var report3 = new InventoryReportBuilder()
            .WithHeader()
            .WithData(inventoryData)
            .WithTotal(inventoryData)
            .Build();

        Console.WriteLine(report3);

        Console.WriteLine("\n\n=== Вариант 4: Кастомный отчёт ===\n");
        var report4 = new ReportBuilder()
            .AddHeader("Отчет по клиентам")
            .AddHeaderInfo("Дата", DateTime.Now.ToString("dd.MM.yyyy"))
            .AddDataLine("Клиент 1: 10 заказов")
            .AddDataLine("Клиент 2: 5 заказов")
            .AddDataLine("Клиент 3: 8 заказов")
            .AddFooter("Всего клиентов", 3)
            .AddFooter("Всего заказов", 23)
            .Build();

        Console.WriteLine(report4);

        Console.WriteLine("\n\n=== Вариант 5: Переиспользование builder ===\n");
        var reusableBuilder = new ReportBuilder();

        // Первый отчёт
        var report5a = reusableBuilder
            .AddHeader("Отчет 1")
            .AddDataLine("Данные 1")
            .Build();
        Console.WriteLine(report5a);

        // Очистка и второй отчёт
        Console.WriteLine("\n---\n");
        var report5b = reusableBuilder
            .Clear()
            .AddHeader("Отчет 2")
            .AddDataLine("Данные 2")
            .AddDataLine("Данные 3")
            .Build();
        Console.WriteLine(report5b);
    }
}
