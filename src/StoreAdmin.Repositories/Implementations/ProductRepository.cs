using Microsoft.EntityFrameworkCore;
using StoreAdmin.Data.Entities;
using StoreAdmin.Repositories.Interfaces;

namespace StoreAdmin.Repositories.Implementations;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context) { }

    public async Task<Product?> GetByIdWithCategoryAsync(int id) =>
        await _dbSet.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<(IEnumerable<Product> items, int totalCount)> GetPagedAsync(
        string? search,
        int? categoryId,
        decimal? minPrice,
        decimal? maxPrice,
        string sortBy,
        bool descending,
        int page,
        int pageSize)
    {
        var query = _dbSet.Include(p => p.Category).AsNoTracking().AsQueryable();

        // Поиск по названию и описанию
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(p =>
                p.Name.Contains(s) ||
                (p.Description != null && p.Description.Contains(s)));
        }

        // Фильтрация по категории и цене
        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        // Сортировка
        query = (sortBy?.ToLowerInvariant(), descending) switch
        {
            ("name", false)  => query.OrderBy(p => p.Name),
            ("name", true)   => query.OrderByDescending(p => p.Name),
            ("price", false) => query.OrderBy(p => p.Price),
            ("price", true)  => query.OrderByDescending(p => p.Price),
            ("stock", false) => query.OrderBy(p => p.Stock),
            ("stock", true)  => query.OrderByDescending(p => p.Stock),
            (_, false)       => query.OrderBy(p => p.Id),
            (_, true)        => query.OrderByDescending(p => p.Id),
        };

        int totalCount = await query.CountAsync();

        // Пагинация
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }
}
