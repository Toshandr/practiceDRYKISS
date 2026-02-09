using System;
using System.Collections.Generic;
using System.Linq;

// HTTP модели
public class HttpRequest
{
    public string Method { get; set; }
    public string Path { get; set; }
    public Dictionary<string, string> Headers { get; set; } = new();
    public byte[] Body { get; set; }
    public string ClientIp { get; set; }
}

public class HttpResponse
{
    public int StatusCode { get; set; }
    public string Body { get; set; }
    public Dictionary<string, string> Headers { get; set; } = new();
}

// Middleware интерфейс
public delegate HttpResponse Middleware(HttpRequest request, Func<HttpRequest, HttpResponse> next);

// Простой middleware pipeline
public class MiddlewarePipeline
{
    private List<Middleware> _middlewares = new();

    public MiddlewarePipeline Use(Middleware middleware)
    {
        _middlewares.Add(middleware);
        return this;
    }

    public HttpResponse Execute(HttpRequest request, Func<HttpRequest, HttpResponse> handler)
    {
        Func<HttpRequest, HttpResponse> pipeline = handler;

        // Строим цепочку в обратном порядке
        for (int i = _middlewares.Count - 1; i >= 0; i--)
        {
            var middleware = _middlewares[i];
            var next = pipeline;
            pipeline = req => middleware(req, next);
        }

        return pipeline(request);
    }
}

// Встроенные middleware
public static class MiddlewareExtensions
{
    // Аутентификация
    public static MiddlewarePipeline UseAuthentication(this MiddlewarePipeline pipeline)
    {
        return pipeline.Use((request, next) =>
        {
            if (!request.Headers.ContainsKey("Authorization"))
            {
                Console.WriteLine("❌ Authentication failed: No token");
                return new HttpResponse { StatusCode = 401, Body = "Unauthorized" };
            }

            var token = request.Headers["Authorization"];
            if (!ValidateToken(token))
            {
                Console.WriteLine("❌ Authentication failed: Invalid token");
                return new HttpResponse { StatusCode = 401, Body = "Unauthorized" };
            }

            Console.WriteLine("✓ Authentication passed");
            return next(request);
        });
    }

    // Логирование
    public static MiddlewarePipeline UseLogging(this MiddlewarePipeline pipeline)
    {
        return pipeline.Use((request, next) =>
        {
            Console.WriteLine($"📝 Request: {request.Method} {request.Path} from {request.ClientIp}");
            var response = next(request);
            Console.WriteLine($"📝 Response: {response.StatusCode}");
            return response;
        });
    }

    // Валидация тела запроса
    public static MiddlewarePipeline UseBodyValidation(this MiddlewarePipeline pipeline)
    {
        return pipeline.Use((request, next) =>
        {
            if (request.Body == null || request.Body.Length == 0)
            {
                Console.WriteLine("❌ Validation failed: Empty body");
                return new HttpResponse { StatusCode = 400, Body = "Bad Request" };
            }

            Console.WriteLine("✓ Body validation passed");
            return next(request);
        });
    }

    // Rate limiting
    public static MiddlewarePipeline UseRateLimiting(this MiddlewarePipeline pipeline, int requestsPerMinute = 60)
    {
        var requestCounts = new Dictionary<string, List<DateTime>>();

        return pipeline.Use((request, next) =>
        {
            var clientIp = request.ClientIp;
            var now = DateTime.Now;

            if (!requestCounts.ContainsKey(clientIp))
                requestCounts[clientIp] = new List<DateTime>();

            // Удаляем старые запросы (старше 1 минуты)
            requestCounts[clientIp] = requestCounts[clientIp]
                .Where(t => (now - t).TotalSeconds < 60)
                .ToList();

            if (requestCounts[clientIp].Count >= requestsPerMinute)
            {
                Console.WriteLine($"❌ Rate limit exceeded for {clientIp}");
                return new HttpResponse { StatusCode = 429, Body = "Too Many Requests" };
            }

            requestCounts[clientIp].Add(now);
            Console.WriteLine("✓ Rate limit check passed");
            return next(request);
        });
    }

    // Обработка исключений
    public static MiddlewarePipeline UseExceptionHandling(this MiddlewarePipeline pipeline)
    {
        return pipeline.Use((request, next) =>
        {
            try
            {
                return next(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Exception: {ex.Message}");
                return new HttpResponse { StatusCode = 500, Body = "Internal Server Error" };
            }
        });
    }

    // Кастомный middleware для проверки метода
    public static MiddlewarePipeline UseMethodValidation(this MiddlewarePipeline pipeline, params string[] allowedMethods)
    {
        return pipeline.Use((request, next) =>
        {
            if (!allowedMethods.Contains(request.Method))
            {
                Console.WriteLine($"❌ Method not allowed: {request.Method}");
                return new HttpResponse { StatusCode = 405, Body = "Method Not Allowed" };
            }

            Console.WriteLine($"✓ Method validation passed: {request.Method}");
            return next(request);
        });
    }

    private static bool ValidateToken(string token)
    {
        return token.StartsWith("Bearer ") && token.Length > 7;
    }
}

// Обработчик бизнес-логики
public class RequestHandler
{
    public HttpResponse HandleRequest(HttpRequest request)
    {
        Console.WriteLine("🔧 Processing business logic...");
        return new HttpResponse
        {
            StatusCode = 200,
            Body = $"Success: Processed {request.Path}"
        };
    }
}

// Пример использования
class Program
{
    static void Main()
    {
        var handler = new RequestHandler();

        Console.WriteLine("=== Вариант 1: Базовый pipeline ===\n");
        var pipeline1 = new MiddlewarePipeline()
            .UseLogging()
            .UseAuthentication()
            .UseBodyValidation();

        var request1 = new HttpRequest
        {
            Method = "POST",
            Path = "/api/users",
            ClientIp = "192.168.1.1",
            Headers = new Dictionary<string, string> { { "Authorization", "Bearer token123" } },
            Body = new byte[] { 1, 2, 3 }
        };

        var response1 = pipeline1.Execute(request1, handler.HandleRequest);
        Console.WriteLine($"Response: {response1.StatusCode} - {response1.Body}\n");

        Console.WriteLine("=== Вариант 2: Полный pipeline ===\n");
        var pipeline2 = new MiddlewarePipeline()
            .UseExceptionHandling()
            .UseLogging()
            .UseAuthentication()
            .UseMethodValidation("GET", "POST", "PUT")
            .UseBodyValidation()
            .UseRateLimiting(100);

        var request2 = new HttpRequest
        {
            Method = "POST",
            Path = "/api/products",
            ClientIp = "192.168.1.2",
            Headers = new Dictionary<string, string> { { "Authorization", "Bearer validtoken" } },
            Body = new byte[] { 1, 2, 3, 4, 5 }
        };

        var response2 = pipeline2.Execute(request2, handler.HandleRequest);
        Console.WriteLine($"Response: {response2.StatusCode} - {response2.Body}\n");

        Console.WriteLine("=== Вариант 3: Ошибка аутентификации ===\n");
        var request3 = new HttpRequest
        {
            Method = "POST",
            Path = "/api/orders",
            ClientIp = "192.168.1.3",
            Headers = new Dictionary<string, string>(),
            Body = new byte[] { 1, 2, 3 }
        };

        var response3 = pipeline2.Execute(request3, handler.HandleRequest);
        Console.WriteLine($"Response: {response3.StatusCode} - {response3.Body}\n");

        Console.WriteLine("=== Вариант 4: Ошибка валидации ===\n");
        var request4 = new HttpRequest
        {
            Method = "POST",
            Path = "/api/data",
            ClientIp = "192.168.1.4",
            Headers = new Dictionary<string, string> { { "Authorization", "Bearer token" } },
            Body = new byte[] { }
        };

        var response4 = pipeline2.Execute(request4, handler.HandleRequest);
        Console.WriteLine($"Response: {response4.StatusCode} - {response4.Body}\n");

        Console.WriteLine("=== Вариант 5: Кастомный pipeline ===\n");
        var pipeline5 = new MiddlewarePipeline()
            .UseLogging()
            .UseMethodValidation("GET", "POST")
            .UseAuthentication();

        var request5 = new HttpRequest
        {
            Method = "DELETE",
            Path = "/api/users/1",
            ClientIp = "192.168.1.5",
            Headers = new Dictionary<string, string> { { "Authorization", "Bearer token" } }
        };

        var response5 = pipeline5.Execute(request5, handler.HandleRequest);
        Console.WriteLine($"Response: {response5.StatusCode} - {response5.Body}");
    }
}
