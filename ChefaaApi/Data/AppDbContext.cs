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
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();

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

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.Property(s => s.Name).HasMaxLength(100).IsRequired();
            entity.Property(s => s.Country).HasMaxLength(60);
            entity.HasIndex(s => s.Name).IsUnique();
        });

        modelBuilder.Entity<Product>()
            .HasOne(p => p.Supplier)
            .WithMany(s => s.Products)
            .HasForeignKey(p => p.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Supplier>().HasData(SeedData.Suppliers);
        modelBuilder.Entity<Category>().HasData(SeedData.Categories);
        modelBuilder.Entity<Product>().HasData(SeedData.Products);
        modelBuilder.Entity<WishlistItem>(entity =>
{
    entity.HasIndex(w => new { w.UserId, w.ProductId }).IsUnique();

    entity.HasOne<User>()
        .WithMany()
        .HasForeignKey(w => w.UserId)
        .OnDelete(DeleteBehavior.Cascade);

    entity.HasOne(w => w.Product)
        .WithMany()
        .HasForeignKey(w => w.ProductId)
        .OnDelete(DeleteBehavior.Cascade);
});

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasIndex(r => new { r.UserId, r.ProductId }).IsUnique();

            entity.Property(r => r.Comment).HasMaxLength(500);

            entity.ToTable(t => t.HasCheckConstraint(
                "CK_Reviews_Rating", "\"Rating\" BETWEEN 1 AND 5"));

            entity.HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(r => r.Product)
                .WithMany()
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}