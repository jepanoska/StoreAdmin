using Microsoft.EntityFrameworkCore;
using StoreAdmin.Data.Entities;
using StoreAdmin.Repositories;
using StoreAdmin.Services.Implementations;

namespace StoreAdmin.WebApi;

/// <summary>Наполнение БД демо-данными при запуске (идемпотентно).</summary>
public static class DbSeeder
{
    private sealed record DemoProduct(
        string Category,
        string Name,
        string Description,
        string Specifications,
        decimal Price,
        int Stock);

    private static readonly DemoProduct[] DemoProducts =
    {
        new("Ноутбуки", "Ноутбук Dell XPS 13",
            "Компактный ультрабук для работы и учёбы.",
            "Экран: 13.4\" OLED\nПроцессор: Intel Core i7-1360P\nОЗУ: 16 ГБ\nНакопитель: SSD 512 ГБ\nВес: 1.26 кг",
            120000, 5),
        new("Ноутбуки", "Ноутбук Lenovo ThinkPad",
            "Надёжный бизнес-ноутбук с классической клавиатурой.",
            "Экран: 14\" IPS\nПроцессор: Intel Core i5-1335U\nОЗУ: 16 ГБ\nНакопитель: SSD 512 ГБ\nВес: 1.4 кг",
            95000, 12),
        new("Смартфоны", "iPhone 15 Pro",
            "Флагманский смартфон Apple в титановом корпусе.",
            "Экран: 6.1\" Super Retina XDR\nПроцессор: A17 Pro\nПамять: 256 ГБ\nКамера: 48 Мп\nАвтономность: до 23 ч видео",
            150000, 8),
        new("Смартфоны", "Samsung Galaxy S24",
            "Компактный флагман Samsung с ярким экраном.",
            "Экран: 6.2\" Dynamic AMOLED 2X\nПроцессор: Exynos 2400\nПамять: 256 ГБ\nКамера: 50 Мп\nАккумулятор: 4000 мА·ч",
            90000, 20),
        new("Аксессуары", "Мышь Logitech MX Master",
            "Эргономичная беспроводная мышь для работы.",
            "Подключение: Bluetooth / USB-ресивер\nСенсор: 8000 DPI\nПитание: до 70 дней\nКнопок: 7",
            8500, 50),
        new("Аксессуары", "Клавиатура Keychron K2",
            "Компактная механическая клавиатура с подсветкой.",
            "Раскладка: 75% (84 клавиши)\nПереключатели: Gateron Brown\nПодключение: Bluetooth / USB-C\nПодсветка: RGB",
            11000, 30),
    };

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

        var categoryNames = DemoProducts.Select(p => p.Category).Distinct().ToList();
        var categories = db.Categories.ToList();

        foreach (var name in categoryNames)
        {
            if (categories.All(c => c.Name != name))
            {
                var category = new Category { Name = name };
                db.Categories.Add(category);
                categories.Add(category);
            }
        }
        await db.SaveChangesAsync();

        var categoryIds = categories.ToDictionary(c => c.Name, c => c.Id);
        var products = db.Products.ToList();

        foreach (var demo in DemoProducts)
        {
            var product = products.FirstOrDefault(p => p.Name == demo.Name);
            if (product is null)
            {
                product = new Product { Name = demo.Name };
                db.Products.Add(product);
                products.Add(product);
            }

            product.Description = demo.Description;
            product.Specifications = demo.Specifications;
            product.Price = demo.Price;
            product.Stock = demo.Stock;
            product.CategoryId = categoryIds[demo.Category];
        }

        await db.SaveChangesAsync();
        logger.LogInformation("Демо-данные категорий и товаров актуальны");
    }
}
