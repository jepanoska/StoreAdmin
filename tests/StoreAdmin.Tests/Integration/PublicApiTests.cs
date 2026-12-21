using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using StoreAdmin.Data.Entities;
using StoreAdmin.Repositories;

namespace StoreAdmin.Tests.Integration;

public class PublicApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public PublicApiTests(CustomWebApplicationFactory factory) => _factory = factory;

    [Fact]
    public async Task Get_Public_Products_Without_Token_Returns_200()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/public/products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Get_Public_Categories_Without_Token_Returns_200()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/public/categories");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Get_Public_Product_Existing_Returns_200()
    {
        int productId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var category = new Category { Name = "Публичная категория" };
            db.Categories.Add(category);
            await db.SaveChangesAsync();

            var product = new Product
            {
                Name = "Публичный товар",
                Description = "Краткое описание",
                Specifications = "Экран: 13\"\nОЗУ: 16 ГБ",
                Price = 100,
                Stock = 1,
                CategoryId = category.Id
            };
            db.Products.Add(product);
            await db.SaveChangesAsync();
            productId = product.Id;
        }

        var client = _factory.CreateClient();

        var response = await client.GetAsync($"/api/public/products/{productId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var dto = await response.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.NotNull(dto);
        Assert.Equal("Публичный товар", dto!.Name);
        Assert.Equal("Краткое описание", dto.Description);
        Assert.Contains("ОЗУ: 16 ГБ", dto.Specifications);
    }

    [Fact]
    public async Task Get_Public_Product_Missing_Returns_404()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/public/products/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private sealed class ProductResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Specifications { get; set; }
    }
}
