using StoreAdmin.Services.DTOs;

namespace StoreAdmin.Services.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetPagedAsync(ProductQueryParameters query);
    Task<ProductDto?> GetByIdAsync(int id);
    Task<ProductDto> CreateAsync(ProductDto dto);
    Task<ProductDto?> UpdateAsync(int id, ProductDto dto);
    Task<bool> DeleteAsync(int id);
    Task<ProductDto?> SetImagePathAsync(int id, string imagePath);
}
