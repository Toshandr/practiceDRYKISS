using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;

// Интерфейс для сериализации
public interface ISerializer
{
    string Serialize(object obj);
}

// JSON сериализатор
public class JsonSerializer : ISerializer
{
    public string Serialize(object obj)
    {
        return JsonConvert.SerializeObject(obj);
    }
}

// Простой JSON сериализатор (без внешних зависимостей)
public class SimpleJsonSerializer : ISerializer
{
    public string Serialize(object obj)
    {
        if (obj == null)
            return "null";

        var properties = obj.GetType().GetProperties();
        var pairs = new List<string>();

        foreach (var prop in properties)
        {
            var value = prop.GetValue(obj);
            var jsonValue = FormatValue(value);
            pairs.Add($"\"{prop.Name}\":{jsonValue}");
        }

        return "{" + string.Join(",", pairs) + "}";
    }

    private string FormatValue(object value)
    {
        if (value == null)
            return "null";

        return value switch
        {
            string s => $"\"{EscapeString(s)}\"",
            bool b => b.ToString().ToLower(),
            DateTime dt => $"\"{dt:yyyy-MM-dd}\"",
            _ => value.ToString()
        };
    }

    private string EscapeString(string s)
    {
        return s.Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r");
    }
}

// XML сериализатор
public class XmlSerializer : ISerializer
{
    public string Serialize(object obj)
    {
        if (obj == null)
            return string.Empty;

        var type = obj.GetType();
        var sb = new StringBuilder();
        sb.Append($"<{type.Name}>");

        var properties = type.GetProperties();
        foreach (var prop in properties)
        {
            var value = prop.GetValue(obj);
            sb.Append($"<{prop.Name}>{EscapeXml(value?.ToString())}</{prop.Name}>");
        }

        sb.Append($"</{type.Name}>");
        return sb.ToString();
    }

    private string EscapeXml(string text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        return text
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&apos;");
    }
}

// CSV сериализатор
public class CsvSerializer : ISerializer
{
    public string Serialize(object obj)
    {
        if (obj == null)
            return string.Empty;

        var type = obj.GetType();
        var properties = type.GetProperties();

        var header = string.Join(",", properties.Select(p => p.Name));
        var values = string.Join(",", properties.Select(p => FormatCsvValue(p.GetValue(obj))));

        return $"{header}\n{values}";
    }

    private string FormatCsvValue(object value)
    {
        if (value == null)
            return string.Empty;

        var str = value.ToString();
        if (str.Contains(",") || str.Contains("\"") || str.Contains("\n"))
            return $"\"{str.Replace("\"", "\"\"")}\"";

        return str;
    }
}

// Модели данных
public class UserDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
}

public class ProductDTO
{
    public int Id { get; set; }
    public string Title { get; set; }
    public decimal Price { get; set; }
}

public class OrderDTO
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
}

// Фасад для сериализации
public class SerializationService
{
    private readonly Dictionary<string, ISerializer> _serializers;

    public SerializationService()
    {
        _serializers = new Dictionary<string, ISerializer>
        {
            { "json", new SimpleJsonSerializer() },
            { "xml", new XmlSerializer() },
            { "csv", new CsvSerializer() }
        };
    }

    public string Serialize(object obj, string format = "json")
    {
        if (!_serializers.ContainsKey(format.ToLower()))
            throw new ArgumentException($"Unknown format: {format}");

        return _serializers[format.ToLower()].Serialize(obj);
    }

    public void RegisterSerializer(string format, ISerializer serializer)
    {
        _serializers[format.ToLower()] = serializer;
    }
}

// Вспомогательный класс для JSON (простая реализация)
public static class JsonConvert
{
    public static string SerializeObject(object obj)
    {
        var serializer = new SimpleJsonSerializer();
        return serializer.Serialize(obj);
    }
}

// Пример использования
class Program
{
    static void Main()
    {
        var service = new SerializationService();

        var user = new UserDTO { Id = 1, Name = "John Doe" };
        var product = new ProductDTO { Id = 101, Title = "Laptop", Price = 999.99m };
        var order = new OrderDTO { Id = 5001, Date = DateTime.Now };

        Console.WriteLine("=== JSON Сериализация ===\n");
        Console.WriteLine(service.Serialize(user, "json"));
        Console.WriteLine(service.Serialize(product, "json"));
        Console.WriteLine(service.Serialize(order, "json"));

        Console.WriteLine("\n=== XML Сериализация ===\n");
        Console.WriteLine(service.Serialize(user, "xml"));
        Console.WriteLine(service.Serialize(product, "xml"));
        Console.WriteLine(service.Serialize(order, "xml"));

        Console.WriteLine("\n=== CSV Сериализация ===\n");
        Console.WriteLine(service.Serialize(user, "csv"));
        Console.WriteLine(service.Serialize(product, "csv"));
        Console.WriteLine(service.Serialize(order, "csv"));

        Console.WriteLine("\n=== Прямое использование сериализаторов ===\n");
        var jsonSerializer = new SimpleJsonSerializer();
        var xmlSerializer = new XmlSerializer();

        Console.WriteLine("JSON: " + jsonSerializer.Serialize(user));
        Console.WriteLine("XML: " + xmlSerializer.Serialize(user));
    }
}
