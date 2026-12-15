using StoreAdmin.Data.Entities;

namespace StoreAdmin.Repositories.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetByIdWithCategoryAsync(int id);

    /// <summary>
    /// Список товаров с пагинацией, поиском, фильтрацией и сортировкой.
    /// </summary>
    Task<(IEnumerable<Product> items, int totalCount)> GetPagedAsync(
        string? search,
        int? categoryId,
        decimal? minPrice,
        decimal? maxPrice,
        string sortBy,
        bool descending,
        int page,
        int pageSize);
}
