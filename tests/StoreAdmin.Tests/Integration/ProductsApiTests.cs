using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using StoreAdmin.Data.Entities;
using StoreAdmin.Repositories;
using StoreAdmin.Services.Implementations;

namespace StoreAdmin.Tests.Integration;

public class CustomWebApplicationFactory : WebApplicationFactory<global::Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Убираем регистрации DbContext (Npgsql) и подменяем на InMemory
            var dbOptions = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (dbOptions is not null) services.Remove(dbOptions);

            var dbContext = services.SingleOrDefault(
                d => d.ServiceType == typeof(AppDbContext));
            if (dbContext is not null) services.Remove(dbContext);

            // Один общий корень — чтобы все DbContext видели одни и те же данные
            services.AddSingleton(new InMemoryDatabaseRoot());
            services.AddDbContext<AppDbContext>((sp, options) =>
                options.UseInMemoryDatabase("TestDb", sp.GetRequiredService<InMemoryDatabaseRoot>()));
        });
    }
}

public class ProductsApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public ProductsApiTests(CustomWebApplicationFactory factory) => _factory = factory;

    private record LoginResponse(string Token);

    private async Task SeedAdminUserAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (!db.Users.Any(u => u.Username == "admin"))
        {
            db.Users.Add(new User
            {
                Username = "admin",
                PasswordHash = PasswordHasher.Hash("admin123"),
                Role = "Admin"
            });
            await db.SaveChangesAsync();
        }
    }

    private async Task<string> GetTokenAsync()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/auth/login", new { username = "admin", password = "admin123" });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        return body!.Token;
    }

    [Fact]
    public async Task Get_Products_Without_Token_Returns_401()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_Products_With_Token_Returns_200()
    {
        await SeedAdminUserAsync();
        var token = await GetTokenAsync();

        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Login_With_Valid_Credentials_Returns_Token()
    {
        await SeedAdminUserAsync();

        var token = await GetTokenAsync();

        Assert.False(string.IsNullOrWhiteSpace(token));
    }
}
