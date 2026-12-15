using AutoMapper;
using Microsoft.Extensions.Logging;
using StoreAdmin.Data.Entities;
using StoreAdmin.Repositories.Interfaces;
using StoreAdmin.Services.DTOs;
using StoreAdmin.Services.Interfaces;

namespace StoreAdmin.Services.Implementations;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;
    private readonly IMapper _mapper;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(ICategoryRepository repo, IMapper mapper, ILogger<CategoryService> logger)
    {
        _repo = repo;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<CategoryDto>> GetAllAsync()
    {
        var categories = await _repo.GetAllAsync();
        return _mapper.Map<IEnumerable<CategoryDto>>(categories);
    }

    public async Task<CategoryDto?> GetByIdAsync(int id)
    {
        var category = await _repo.GetByIdAsync(id);
        return category is null ? null : _mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> CreateAsync(CategoryDto dto)
    {
        var category = _mapper.Map<Category>(dto);
        await _repo.AddAsync(category);
        await _repo.SaveAsync();

        _logger.LogInformation("Создана категория #{Id} '{Name}'", category.Id, category.Name);
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto?> UpdateAsync(int id, CategoryDto dto)
    {
        var category = await _repo.GetByIdAsync(id);
        if (category is null) return null;

        _mapper.Map(dto, category);
        _repo.Update(category);
        await _repo.SaveAsync();

        _logger.LogInformation("Обновлена категория #{Id}", id);
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _repo.GetByIdAsync(id);
        if (category is null) return false;

        if (category.Products.Count > 0)
            throw new InvalidOperationException("Нельзя удалить категорию, в которой есть товары");

        _repo.Delete(category);
        await _repo.SaveAsync();

        _logger.LogInformation("Удалена категория #{Id}", id);
        return true;
    }
}
