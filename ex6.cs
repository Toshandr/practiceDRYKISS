using System;
using System.Collections.Generic;
using System.Configuration;

// Единый сервис конфигурации
public class ConfigurationService
{
    private readonly Dictionary<string, string> _config;

    public ConfigurationService()
    {
        _config = new Dictionary<string, string>();
        LoadConfiguration();
    }

    private void LoadConfiguration()
    {
        // Загрузка из AppSettings
        foreach (string key in ConfigurationManager.AppSettings)
        {
            _config[key] = ConfigurationManager.AppSettings[key];
        }
    }

    public string GetString(string key, string defaultValue = null)
    {
        return _config.ContainsKey(key) ? _config[key] : defaultValue;
    }

    public int GetInt(string key, int defaultValue = 0)
    {
        if (_config.ContainsKey(key) && int.TryParse(_config[key], out var value))
            return value;
        return defaultValue;
    }

    public bool GetBool(string key, bool defaultValue = false)
    {
        if (_config.ContainsKey(key) && bool.TryParse(_config[key], out var value))
            return value;
        return defaultValue;
    }

    public T GetValue<T>(string key, T defaultValue = default)
    {
        if (!_config.ContainsKey(key))
            return defaultValue;

        try
        {
            return (T)Convert.ChangeType(_config[key], typeof(T));
        }
        catch
        {
            return defaultValue;
        }
    }
}

// Сервисы используют единый ConfigurationService
public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(ConfigurationService config)
    {
        _connectionString = config.GetString("Database:ConnectionString", "DefaultConnection");
    }

    public void Connect()
    {
        Console.WriteLine($"Connecting to database: {_connectionString}");
    }
}

public class EmailService
{
    private readonly string _smtpServer;
    private readonly int _smtpPort;

    public EmailService(ConfigurationService config)
    {
        _smtpServer = config.GetString("Email:SmtpServer", "localhost");
        _smtpPort = config.GetInt("Email:SmtpPort", 25);
    }

    public void SendEmail(string to, string subject)
    {
        Console.WriteLine($"Sending email to {to} via {_smtpServer}:{_smtpPort}");
    }
}

public class LoggingService
{
    private readonly string _logPath;

    public LoggingService(ConfigurationService config)
    {
        _logPath = config.GetString("Logging:Path", "C:\\logs");
    }

    public void Log(string message)
    {
        Console.WriteLine($"[{_logPath}] {message}");
    }
}

public class CacheService
{
    private readonly int _cacheTimeout;
    private readonly bool _cacheEnabled;

    public CacheService(ConfigurationService config)
    {
        _cacheTimeout = config.GetInt("Cache:Timeout", 3600);
        _cacheEnabled = config.GetBool("Cache:Enabled", true);
    }

    public void Initialize()
    {
        Console.WriteLine($"Cache initialized - Enabled: {_cacheEnabled}, Timeout: {_cacheTimeout}s");
    }
}


