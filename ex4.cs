using System;
using System.Collections.Generic;

// Общий компонент кэширования
public class Cache<TKey, TValue>
{
    private readonly Dictionary<TKey, TValue> _cache = new();
    private readonly object _cacheLock = new object();

    public TValue GetOrLoad(TKey key, Func<TKey, TValue> loader)
    {
        lock (_cacheLock)
        {
            if (_cache.ContainsKey(key))
                return _cache[key];
        }

        var value = loader(key);

        lock (_cacheLock)
        {
            if (!_cache.ContainsKey(key))
                _cache[key] = value;
        }

        return value;
    }

    public void Clear()
    {
        lock (_cacheLock)
        {
            _cache.Clear();
        }
    }
}

// Модели
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
}

// Сервисы используют общий компонент кэширования
public class ProductService
{
    private readonly Cache<int, Product> _cache = new();

    public Product GetProduct(int id)
    {
        return _cache.GetOrLoad(id, LoadFromDatabase);
    }

    private Product LoadFromDatabase(int id)
    {
        // Имитация загрузки из БД
        return new Product { Id = id, Name = $"Product {id}" };
    }
}

public class UserService
{
    private readonly Cache<int, User> _cache = new();

    public User GetUser(int id)
    {
        return _cache.GetOrLoad(id, LoadFromDatabase);
    }

    private User LoadFromDatabase(int id)
    {
        // Имитация загрузки из БД
        return new User { Id = id, Name = $"User {id}" };
    }
}

