using System;
using System.Collections.Generic;
using System.Linq;

// Базовый интерфейс для всех сущностей
public interface IEntity
{
    int Id { get; set; }
}

// Модели данных
public class User : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}

public class Product : IEntity
{
    public int Id { get; set; }
    public string Title { get; set; }
    public decimal Price { get; set; }
}

public class Order : IEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; }
}

// Имитация DbContext
public class DbContext
{
    private Dictionary<Type, List<IEntity>> _data = new();

    public DbSet<T> Set<T>() where T : class, IEntity
    {
        var type = typeof(T);
        if (!_data.ContainsKey(type))
            _data[type] = new List<IEntity>();
        return new DbSet<T>(_data[type]);
    }

    public void SaveChanges()
    {
        // Имитация сохранения
    }
}

// Имитация DbSet
public class DbSet<T> where T : class, IEntity
{
    private List<IEntity> _data;

    public DbSet(List<IEntity> data)
    {
        _data = data;
    }

    public T Find(int id)
    {
        return _data.FirstOrDefault(e => e.Id == id) as T;
    }

    public void Add(T entity)
    {
        if (entity.Id == 0)
            entity.Id = _data.Count + 1;
        _data.Add(entity);
    }

    public void Remove(T entity)
    {
        _data.Remove(entity);
    }

    public List<T> ToList()
    {
        return _data.Cast<T>().ToList();
    }

    public IQueryable<T> AsQueryable()
    {
        return _data.Cast<T>().AsQueryable();
    }
}

// Generic репозиторий
public interface IRepository<T> where T : class, IEntity
{
    T GetById(int id);
    IEnumerable<T> GetAll();
    void Add(T entity);
    void Update(T entity);
    void Delete(int id);
    void SaveChanges();
}

public class Repository<T> : IRepository<T> where T : class, IEntity
{
    protected readonly DbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(DbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual T GetById(int id)
    {
        return _dbSet.Find(id);
    }

    public virtual IEnumerable<T> GetAll()
    {
        return _dbSet.ToList();
    }

    public virtual void Add(T entity)
    {
        _dbSet.Add(entity);
        SaveChanges();
    }

    public virtual void Update(T entity)
    {
        // Имитация обновления
        var existing = GetById(entity.Id);
        if (existing != null)
        {
            _dbSet.Remove(existing);
            _dbSet.Add(entity);
            SaveChanges();
        }
    }

    public virtual void Delete(int id)
    {
        var entity = GetById(id);
        if (entity != null)
        {
            _dbSet.Remove(entity);
            SaveChanges();
        }
    }

    public virtual void SaveChanges()
    {
        _context.SaveChanges();
    }
}

// Специализированные репозитории (если нужна дополнительная логика)
public class UserRepository : Repository<User>
{
    public UserRepository(DbContext context) : base(context) { }

    public User GetByEmail(string email)
    {
        return _dbSet.AsQueryable().FirstOrDefault(u => u.Email == email);
    }
}

public class ProductRepository : Repository<Product>
{
    public ProductRepository(DbContext context) : base(context) { }

    public IEnumerable<Product> GetByPriceRange(decimal minPrice, decimal maxPrice)
    {
        return _dbSet.AsQueryable()
            .Where(p => p.Price >= minPrice && p.Price <= maxPrice)
            .ToList();
    }
}

public class OrderRepository : Repository<Order>
{
    public OrderRepository(DbContext context) : base(context) { }

    public IEnumerable<Order> GetByUserId(int userId)
    {
        return _dbSet.AsQueryable()
            .Where(o => o.UserId == userId)
            .ToList();
    }
}

// Unit of Work паттерн (опционально)
public class UnitOfWork
{
    private readonly DbContext _context;
    private UserRepository _userRepository;
    private ProductRepository _productRepository;
    private OrderRepository _orderRepository;

    public UnitOfWork(DbContext context)
    {
        _context = context;
    }

    public UserRepository Users => _userRepository ??= new UserRepository(_context);
    public ProductRepository Products => _productRepository ??= new ProductRepository(_context);
    public OrderRepository Orders => _orderRepository ??= new OrderRepository(_context);

    public void SaveChanges()
    {
        _context.SaveChanges();
    }
}

// Пример использования
class Program
{
    static void Main()
    {
        var context = new DbContext();

        Console.WriteLine("=== Generic Repository ===\n");

        // Использование generic репозитория напрямую
        var userRepo = new Repository<User>(context);
        var productRepo = new Repository<Product>(context);

        var user = new User { Name = "John Doe", Email = "john@example.com" };
        userRepo.Add(user);
        Console.WriteLine($"✓ Added user: {user.Name}");

        var product = new Product { Title = "Laptop", Price = 999.99m };
        productRepo.Add(product);
        Console.WriteLine($"✓ Added product: {product.Title}");

        Console.WriteLine($"\nAll users: {userRepo.GetAll().Count()}");
        Console.WriteLine($"All products: {productRepo.GetAll().Count()}");

        Console.WriteLine("\n=== Specialized Repositories ===\n");

        // Использование специализированных репозиториев
        var specialUserRepo = new UserRepository(context);
        var specialProductRepo = new ProductRepository(context);
        var orderRepo = new OrderRepository(context);

        var user2 = new User { Name = "Jane Smith", Email = "jane@example.com" };
        specialUserRepo.Add(user2);

        var foundUser = specialUserRepo.GetByEmail("jane@example.com");
        Console.WriteLine($"✓ Found user by email: {foundUser?.Name}");

        var product2 = new Product { Title = "Mouse", Price = 25.99m };
        var product3 = new Product { Title = "Monitor", Price = 399.99m };
        specialProductRepo.Add(product2);
        specialProductRepo.Add(product3);

        var expensiveProducts = specialProductRepo.GetByPriceRange(100, 500);
        Console.WriteLine($"✓ Products in range $100-$500: {expensiveProducts.Count()}");

        var order = new Order { UserId = 1, CreatedAt = DateTime.Now };
        orderRepo.Add(order);

        var userOrders = orderRepo.GetByUserId(1);
        Console.WriteLine($"✓ Orders for user 1: {userOrders.Count()}");

        Console.WriteLine("\n=== Unit of Work Pattern ===\n");

        var unitOfWork = new UnitOfWork(context);

        var user3 = new User { Name = "Bob Wilson", Email = "bob@example.com" };
        unitOfWork.Users.Add(user3);

        var product4 = new Product { Title = "Keyboard", Price = 79.99m };
        unitOfWork.Products.Add(product4);

        var order2 = new Order { UserId = 3, CreatedAt = DateTime.Now };
        unitOfWork.Orders.Add(order2);

        unitOfWork.SaveChanges();

        Console.WriteLine($"✓ Total users: {unitOfWork.Users.GetAll().Count()}");
        Console.WriteLine($"✓ Total products: {unitOfWork.Products.GetAll().Count()}");
        Console.WriteLine($"✓ Total orders: {unitOfWork.Orders.GetAll().Count()}");
    }
}
