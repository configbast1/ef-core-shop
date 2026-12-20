using Microsoft.EntityFrameworkCore;
using ShopRepository.Models;

namespace ShopRepository;

/// <summary>Контекст бази даних (SQLite). Зв'язані дані не підвантажуються автоматично.</summary>
public class ShopContext : DbContext
{
    private readonly string _path;
    public ShopContext(string path) => _path = path;

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnConfiguring(DbContextOptionsBuilder o) => o.UseSqlite($"Data Source={_path}");
}