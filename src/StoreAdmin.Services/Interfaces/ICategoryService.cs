using StoreAdmin.Services.DTOs;

namespace StoreAdmin.Services.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetAllAsync();
    Task<CategoryDto?> GetByIdAsync(int id);
    Task<CategoryDto> CreateAsync(CategoryDto dto);
    Task<CategoryDto?> UpdateAsync(int id, CategoryDto dto);
    Task<bool> DeleteAsync(int id);
}
