using Microsoft.EntityFrameworkCore;
using StoreAdmin.Data.Entities;
using StoreAdmin.Repositories;
using StoreAdmin.Services.Implementations;

namespace StoreAdmin.WebApi;

/// <summary>Наполнение БД демо-данными при первом запуске.</summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, ILogger logger)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (!db.Users.Any())
        {
            db.Users.Add(new User
            {
                Username = "admin",
                PasswordHash = PasswordHasher.Hash("admin123"),
                Role = "Admin"
            });
            db.Users.Add(new User
            {
                Username = "manager",
                PasswordHash = PasswordHasher.Hash("manager123"),
                Role = "Manager"
            });
            await db.SaveChangesAsync();
            logger.LogInformation("Созданы пользователи admin/manager");
        }

        if (!db.Categories.Any())
        {
            var laptops = new Category { Name = "Ноутбуки" };
            var phones = new Category { Name = "Смартфоны" };
            var accessories = new Category { Name = "Аксессуары" };
            db.Categories.AddRange(laptops, phones, accessories);
            await db.SaveChangesAsync();

            db.Products.AddRange(
                new Product { Name = "Ноутбук Dell XPS 13", Description = "Ультрабук 13\"", Price = 120000, Stock = 5, CategoryId = laptops.Id },
                new Product { Name = "Ноутбук Lenovo ThinkPad", Description = "Бизнес-ноутбук", Price = 95000, Stock = 12, CategoryId = laptops.Id },
                new Product { Name = "iPhone 15 Pro", Description = "Флагман Apple", Price = 150000, Stock = 8, CategoryId = phones.Id },
                new Product { Name = "Samsung Galaxy S24", Description = "Флагман Samsung", Price = 90000, Stock = 20, CategoryId = phones.Id },
                new Product { Name = "Мышь Logitech MX Master", Description = "Беспроводная мышь", Price = 8500, Stock = 50, CategoryId = accessories.Id },
                new Product { Name = "Клавиатура Keychron K2", Description = "Механическая клавиатура", Price = 11000, Stock = 30, CategoryId = accessories.Id }
            );
            await db.SaveChangesAsync();
            logger.LogInformation("Созданы демо-категории и товары");
        }
    }
}
