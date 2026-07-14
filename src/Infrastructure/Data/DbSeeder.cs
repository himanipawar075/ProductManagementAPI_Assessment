using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

/// <summary>
/// Ensures the database exists and seeds a default admin user plus sample data
/// so the API is usable immediately after startup.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, IPasswordHasher passwordHasher)
    {
        await context.Database.EnsureCreatedAsync();

        if (!await context.Users.AnyAsync())
        {
            context.Users.Add(new User
            {
                Username = "admin",
                Email = "admin@productapi.local",
                PasswordHash = passwordHasher.Hash("Admin@123"),
                Role = Roles.Admin
            });
        }

        if (!await context.Products.AnyAsync())
        {
            var laptop = new Product
            {
                ProductName = "Sample Laptop",
                CreatedBy = "system",
                CreatedOn = DateTime.UtcNow,
                Items = new List<Item> { new() { Quantity = 25 } }
            };
            var mouse = new Product
            {
                ProductName = "Sample Mouse",
                CreatedBy = "system",
                CreatedOn = DateTime.UtcNow,
                Items = new List<Item> { new() { Quantity = 100 } }
            };
            context.Products.AddRange(laptop, mouse);
        }

        await context.SaveChangesAsync();
    }
}
