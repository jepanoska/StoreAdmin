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
        int Stock,
        string ImagePath);

    private static readonly DemoProduct[] DemoProducts =
    {
        new("Ноутбуки", "Ноутбук Dell XPS 13",
            "Компактный ультрабук для работы и учёбы.",
            "Экран: 13.4\" OLED\nПроцессор: Intel Core i7-1360P\nОЗУ: 16 ГБ\nНакопитель: SSD 512 ГБ\nВес: 1.26 кг",
            120000, 5, "images/products/dell-xps-13.jpg"),
        new("Ноутбуки", "Ноутбук Lenovo ThinkPad",
            "Надёжный бизнес-ноутбук с классической клавиатурой.",
            "Экран: 14\" IPS\nПроцессор: Intel Core i5-1335U\nОЗУ: 16 ГБ\nНакопитель: SSD 512 ГБ\nВес: 1.4 кг",
            95000, 12, "images/products/lenovo-thinkpad.jpg"),
        new("Смартфоны", "iPhone 15 Pro",
            "Флагманский смартфон Apple в титановом корпусе.",
            "Экран: 6.1\" Super Retina XDR\nПроцессор: A17 Pro\nПамять: 256 ГБ\nКамера: 48 Мп\nАвтономность: до 23 ч видео",
            150000, 8, "images/products/iphone-15-pro.jpg"),
        new("Смартфоны", "Samsung Galaxy S24",
            "Компактный флагман Samsung с ярким экраном.",
            "Экран: 6.2\" Dynamic AMOLED 2X\nПроцессор: Exynos 2400\nПамять: 256 ГБ\nКамера: 50 Мп\nАккумулятор: 4000 мА·ч",
            90000, 20, "images/products/samsung-galaxy-s24.jpg"),
        new("Аксессуары", "Мышь Logitech MX Master",
            "Эргономичная беспроводная мышь для работы.",
            "Подключение: Bluetooth / USB-ресивер\nСенсор: 8000 DPI\nПитание: до 70 дней\nКнопок: 7",
            8500, 50, "images/products/logitech-mx-master.jpg"),
        new("Аксессуары", "Клавиатура Keychron K2",
            "Компактная механическая клавиатура с подсветкой.",
            "Раскладка: 75% (84 клавиши)\nПереключатели: Gateron Brown\nПодключение: Bluetooth / USB-C\nПодсветка: RGB",
            11000, 30, "images/products/keychron-k2.jpg"),
    };

    public static async Task SeedAsync(IServiceProvider services, ILogger logger)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var usernames = db.Users.Select(u => u.Username).ToList();
        var usersAdded = false;

        if (!usernames.Contains("admin"))
        {
            db.Users.Add(new User
            {
                Username = "admin",
                PasswordHash = PasswordHasher.Hash("admin123"),
                Role = "Admin"
            });
            usersAdded = true;
        }

        if (!usernames.Contains("manager"))
        {
            db.Users.Add(new User
            {
                Username = "manager",
                PasswordHash = PasswordHasher.Hash("manager123"),
                Role = "Manager"
            });
            usersAdded = true;
        }

        if (!usernames.Contains("customer"))
        {
            db.Users.Add(new User
            {
                Username = "customer",
                PasswordHash = PasswordHasher.Hash("customer123"),
                Role = "Customer"
            });
            usersAdded = true;
        }

        if (usersAdded)
        {
            await db.SaveChangesAsync();
            logger.LogInformation("Созданы/добавлены пользователи admin, manager, customer");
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
                product = new Product
                {
                    Name = demo.Name,
                    Description = demo.Description,
                    Specifications = demo.Specifications,
                    Price = demo.Price,
                    Stock = demo.Stock,
                    CategoryId = categoryIds[demo.Category],
                    ImagePath = demo.ImagePath
                };
                db.Products.Add(product);
                products.Add(product);
            }
            else
            {
                // Обновляем описание/характеристики/категорию, но не трогаем остаток и цену,
                // чтобы сохранялись покупки (списание остатка) и изменения администратора.
                product.Description = demo.Description;
                product.Specifications = demo.Specifications;
                product.CategoryId = categoryIds[demo.Category];
                if (string.IsNullOrEmpty(product.ImagePath))
                {
                    product.ImagePath = demo.ImagePath;
                }
            }
        }

        await db.SaveChangesAsync();
        logger.LogInformation("Демо-данные категорий и товаров актуальны");
    }
}
