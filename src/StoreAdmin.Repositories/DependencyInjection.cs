using Microsoft.Extensions.DependencyInjection;
using StoreAdmin.Repositories.Implementations;
using StoreAdmin.Repositories.Interfaces;

namespace StoreAdmin.Repositories;

/// <summary>Регистрация репозиториев в DI-контейнере.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        return services;
    }
}
