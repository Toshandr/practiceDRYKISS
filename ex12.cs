using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// Запись в кэше с временем жизни
public class CacheEntry<T>
{
    public T Value { get; set; }
    public DateTime Timestamp { get; set; }
    public TimeSpan TTL { get; set; }

    public bool IsExpired => DateTime.Now - Timestamp > TTL;
}

// Универсальный кэш с TTL
public class CacheWithTTL<TKey, TValue>
{
    private readonly Dictionary<TKey, CacheEntry<TValue>> _cache = new();
    private readonly object _cacheLock = new object();
    private readonly TimeSpan _defaultTTL;

    public CacheWithTTL(TimeSpan? defaultTTL = null)
    {
        _defaultTTL = defaultTTL ?? TimeSpan.FromMinutes(30);
    }

    public bool TryGetValue(TKey key, out TValue value)
    {
        lock (_cacheLock)
        {
            if (_cache.ContainsKey(key))
            {
                var entry = _cache[key];
                if (!entry.IsExpired)
                {
                    value = entry.Value;
                    return true;
                }
                else
                {
                    _cache.Remove(key);
                }
            }
        }

        value = default;
        return false;
    }

    public void Set(TKey key, TValue value, TimeSpan? ttl = null)
    {
        lock (_cacheLock)
        {
            _cache[key] = new CacheEntry<TValue>
            {
                Value = value,
                Timestamp = DateTime.Now,
                TTL = ttl ?? _defaultTTL
            };
        }
    }

    public async Task<TValue> GetOrLoadAsync(TKey key, Func<TKey, Task<TValue>> loader, TimeSpan? ttl = null)
    {
        if (TryGetValue(key, out var cachedValue))
            return cachedValue;

        var value = await loader(key);
        Set(key, value, ttl);
        return value;
    }

    public void Clear()
    {
        lock (_cacheLock)
        {
            _cache.Clear();
        }
    }

    public void RemoveExpired()
    {
        lock (_cacheLock)
        {
            var expiredKeys = new List<TKey>();
            foreach (var kvp in _cache)
            {
                if (kvp.Value.IsExpired)
                    expiredKeys.Add(kvp.Key);
            }

            foreach (var key in expiredKeys)
                _cache.Remove(key);
        }
    }

    public int Count
    {
        get
        {
            lock (_cacheLock)
            {
                return _cache.Count;
            }
        }
    }
}

// Модели данных
public class WeatherData
{
    public string City { get; set; }
    public double Temperature { get; set; }
    public string Condition { get; set; }
}

public class StockPrice
{
    public string Symbol { get; set; }
    public decimal Price { get; set; }
    public DateTime LastUpdate { get; set; }
}

// Сервисы используют универсальный кэш
public class WeatherService
{
    private readonly CacheWithTTL<string, WeatherData> _cache;

    public WeatherService()
    {
        // TTL 30 минут по умолчанию
        _cache = new CacheWithTTL<string, WeatherData>(TimeSpan.FromMinutes(30));
    }

    public async Task<WeatherData> GetWeatherAsync(string city)
    {
        return await _cache.GetOrLoadAsync(city, FetchFromAPI);
    }

    private async Task<WeatherData> FetchFromAPI(string city)
    {
        // Имитация API запроса
        await Task.Delay(100);
        Console.WriteLine($"📡 Fetching weather for {city} from API...");
        return new WeatherData
        {
            City = city,
            Temperature = 22.5,
            Condition = "Sunny"
        };
    }
}

public class StockService
{
    private readonly CacheWithTTL<string, StockPrice> _cache;

    public StockService()
    {
        // TTL 5 минут для акций (более частые обновления)
        _cache = new CacheWithTTL<string, StockPrice>(TimeSpan.FromMinutes(5));
    }

    public async Task<StockPrice> GetStockPriceAsync(string symbol)
    {
        return await _cache.GetOrLoadAsync(symbol, FetchStockPrice);
    }

    private async Task<StockPrice> FetchStockPrice(string symbol)
    {
        // Имитация API запроса
        await Task.Delay(100);
        Console.WriteLine($"📈 Fetching stock price for {symbol} from API...");
        return new StockPrice
        {
            Symbol = symbol,
            Price = 150.75m,
            LastUpdate = DateTime.Now
        };
    }
}

// Альтернативный вариант с кастомным TTL для каждого запроса
public class CurrencyService
{
    private readonly CacheWithTTL<string, decimal> _cache;

    public CurrencyService()
    {
        _cache = new CacheWithTTL<string, decimal>();
    }

    public async Task<decimal> GetExchangeRateAsync(string pair, TimeSpan? ttl = null)
    {
        // Можно переопределить TTL для конкретного запроса
        return await _cache.GetOrLoadAsync(pair, FetchExchangeRate, ttl ?? TimeSpan.FromMinutes(10));
    }

    private async Task<decimal> FetchExchangeRate(string pair)
    {
        await Task.Delay(100);
        Console.WriteLine($"💱 Fetching exchange rate for {pair} from API...");
        return 1.25m;
    }
}

// Пример использования
class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Weather Service (30 min TTL) ===\n");
        var weatherService = new WeatherService();

        var weather1 = await weatherService.GetWeatherAsync("London");
        Console.WriteLine($"Weather: {weather1.City} - {weather1.Temperature}°C - {weather1.Condition}");

        Console.WriteLine("\n--- Второй запрос (из кэша) ---");
        var weather2 = await weatherService.GetWeatherAsync("London");
        Console.WriteLine($"Weather: {weather2.City} - {weather2.Temperature}°C - {weather2.Condition}");

        Console.WriteLine("\n\n=== Stock Service (5 min TTL) ===\n");
        var stockService = new StockService();

        var stock1 = await stockService.GetStockPriceAsync("AAPL");
        Console.WriteLine($"Stock: {stock1.Symbol} - ${stock1.Price}");

        Console.WriteLine("\n--- Второй запрос (из кэша) ---");
        var stock2 = await stockService.GetStockPriceAsync("AAPL");
        Console.WriteLine($"Stock: {stock2.Symbol} - ${stock2.Price}");

        Console.WriteLine("\n\n=== Currency Service (кастомный TTL) ===\n");
        var currencyService = new CurrencyService();

        var rate1 = await currencyService.GetExchangeRateAsync("EUR/USD");
        Console.WriteLine($"Exchange rate: {rate1}");

        Console.WriteLine("\n--- Второй запрос (из кэша) ---");
        var rate2 = await currencyService.GetExchangeRateAsync("EUR/USD");
        Console.WriteLine($"Exchange rate: {rate2}");

        Console.WriteLine("\n--- Запрос с кастомным TTL (1 сек) ---");
        var rate3 = await currencyService.GetExchangeRateAsync("GBP/USD", TimeSpan.FromSeconds(1));
        Console.WriteLine($"Exchange rate: {rate3}");

        Console.WriteLine("\n--- Ожидание 1.5 сек ---");
        await Task.Delay(1500);

        Console.WriteLine("--- Запрос после истечения TTL ---");
        var rate4 = await currencyService.GetExchangeRateAsync("GBP/USD");
        Console.WriteLine($"Exchange rate: {rate4}");
    }
}
