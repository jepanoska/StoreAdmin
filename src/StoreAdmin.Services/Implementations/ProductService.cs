using AutoMapper;
using Microsoft.Extensions.Logging;
using StoreAdmin.Data.Entities;
using StoreAdmin.Repositories.Interfaces;
using StoreAdmin.Services.DTOs;
using StoreAdmin.Services.Interfaces;

namespace StoreAdmin.Services.Implementations;

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IProductRepository repo, IMapper mapper, ILogger<ProductService> logger)
    {
        _repo = repo;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResult<ProductDto>> GetPagedAsync(ProductQueryParameters q)
    {
        int page = Math.Max(1, q.Page);
        int pageSize = Math.Clamp(q.PageSize, 1, 100);

        var (items, total) = await _repo.GetPagedAsync(
            q.Search, q.CategoryId, q.MinPrice, q.MaxPrice, q.SortBy, q.Descending, page, pageSize);

        _logger.LogInformation("Запрошен список товаров: страница {Page}, найдено {Total}", page, total);

        return new PagedResult<ProductDto>
        {
            Items = _mapper.Map<IEnumerable<ProductDto>>(items),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _repo.GetByIdWithCategoryAsync(id);
        return product is null ? null : _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> CreateAsync(ProductDto dto)
    {
        var product = _mapper.Map<Product>(dto);
        await _repo.AddAsync(product);
        await _repo.SaveAsync();

        _logger.LogInformation("Создан товар #{Id} '{Name}'", product.Id, product.Name);
        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto?> UpdateAsync(int id, ProductDto dto)
    {
        var product = await _repo.GetByIdAsync(id);
        if (product is null) return null;

        _mapper.Map(dto, product);
        _repo.Update(product);
        await _repo.SaveAsync();

        _logger.LogInformation("Обновлён товар #{Id}", id);
        return _mapper.Map<ProductDto>(product);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _repo.GetByIdAsync(id);
        if (product is null) return false;

        _repo.Delete(product);
        await _repo.SaveAsync();

        _logger.LogInformation("Удалён товар #{Id}", id);
        return true;
    }

    public async Task<ProductDto?> SetImagePathAsync(int id, string imagePath)
    {
        var product = await _repo.GetByIdAsync(id);
        if (product is null) return null;

        product.ImagePath = imagePath;
        _repo.Update(product);
        await _repo.SaveAsync();
        return _mapper.Map<ProductDto>(product);
    }
}
