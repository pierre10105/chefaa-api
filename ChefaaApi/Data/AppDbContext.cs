using ChefaaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChefaaApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email).IsUnique();

        modelBuilder.Entity<User>()
            .Property(u => u.Role).HasConversion<string>();

        modelBuilder.Entity<Order>()
            .Property(o => o.Status).HasConversion<string>();

        modelBuilder.Entity<Product>()
            .Property(p => p.Price).HasPrecision(10, 2);
        modelBuilder.Entity<Order>()
            .Property(o => o.TotalPrice).HasPrecision(10, 2);
        modelBuilder.Entity<OrderItem>()
            .Property(i => i.UnitPrice).HasPrecision(10, 2);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Customer)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
      
        modelBuilder.Entity<Category>().HasData(SeedData.Categories);
        modelBuilder.Entity<Product>().HasData(SeedData.Products);
    }
}