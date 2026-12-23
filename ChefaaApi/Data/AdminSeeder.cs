using ChefaaApi.Enums;
using ChefaaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChefaaApi.Data;

public static class AdminSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await SyncSequencesAsync(db);

        const string email = "admin@chefaa.com";

        if (await db.Users.AnyAsync(u => u.Email == email))
            return;

        db.Users.Add(new User
        {
            FullName = "Store Admin",
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            PhoneNumber = "01000000000",
            Role = Role.Admin
        });
        await db.SaveChangesAsync();
    }

    // Seed rows use fixed IDs, so move PostgreSQL's counters past them
    private static async Task SyncSequencesAsync(AppDbContext db)
    {
        await db.Database.ExecuteSqlRawAsync(
            """SELECT setval(pg_get_serial_sequence('"Products"', 'ProductId'), COALESCE((SELECT MAX("ProductId") FROM "Products"), 1))""");
        await db.Database.ExecuteSqlRawAsync(
            """SELECT setval(pg_get_serial_sequence('"Categories"', 'CategoryId'), COALESCE((SELECT MAX("CategoryId") FROM "Categories"), 1))""");
        await db.Database.ExecuteSqlRawAsync(
            """SELECT setval(pg_get_serial_sequence('"Suppliers"', 'SupplierId'), COALESCE((SELECT MAX("SupplierId") FROM "Suppliers"), 1))""");
    }
}