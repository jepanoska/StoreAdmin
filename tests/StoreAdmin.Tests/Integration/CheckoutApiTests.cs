using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using StoreAdmin.Data.Entities;
using StoreAdmin.Repositories;

namespace StoreAdmin.Tests.Integration;

public class CheckoutApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public CheckoutApiTests(CustomWebApplicationFactory factory) => _factory = factory;

    private async Task<int> SeedProductAsync(int stock)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (!db.Users.Any(u => u.Username == "customer"))
        {
            db.Users.Add(new User { Username = "customer", PasswordHash = "x", Role = "Customer" });
            await db.SaveChangesAsync();
        }

        var category = new Category { Name = "Checkout category" };
        db.Categories.Add(category);
        await db.SaveChangesAsync();

        var product = new Product
        {
            Name = "Checkout product",
            Price = 100,
            Stock = stock,
            CategoryId = category.Id
        };
        db.Products.Add(product);
        await db.SaveChangesAsync();

        return product.Id;
    }

    [Fact]
    public async Task Checkout_Decreases_Stock_Exactly_By_Purchased_Quantity()
    {
        var productId = await SeedProductAsync(stock: 5);
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/public/checkout", new
        {
            items = new[] { new { productId, quantity = 2 } }
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var product = await db.Products.FindAsync(productId);
        Assert.NotNull(product);
        Assert.Equal(3, product!.Stock);

        var order = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(order);
        Assert.Equal(200m, order!.TotalAmount);
        Assert.Equal("Paid", order.Status);
    }

    [Fact]
    public async Task Checkout_When_Buying_All_Remaining_Sets_Stock_To_Zero()
    {
        var productId = await SeedProductAsync(stock: 2);
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/public/checkout", new
        {
            items = new[] { new { productId, quantity = 2 } }
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var product = await db.Products.FindAsync(productId);
        Assert.Equal(0, product!.Stock);
    }

    [Fact]
    public async Task Checkout_With_Insufficient_Stock_Returns_400_And_Keeps_Stock()
    {
        var productId = await SeedProductAsync(stock: 1);
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/public/checkout", new
        {
            items = new[] { new { productId, quantity = 5 } }
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var product = await db.Products.FindAsync(productId);
        Assert.Equal(1, product!.Stock);
    }

    private sealed class OrderResponse
    {
        public int Id { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
