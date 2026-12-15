using Microsoft.Extensions.DependencyInjection;
using StoreAdmin.Services.Implementations;
using StoreAdmin.Services.Interfaces;

namespace StoreAdmin.Services;

/// <summary>Регистрация сервисов бизнес-логики в DI-контейнере.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITokenService, TokenService>();
        return services;
    }
}
