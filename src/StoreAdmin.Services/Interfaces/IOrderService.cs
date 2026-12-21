using StoreAdmin.Services.DTOs;

namespace StoreAdmin.Services.Interfaces;

public interface IOrderService
{
    Task<IEnumerable<OrderDto>> GetAllAsync();
    Task<OrderDto?> GetByIdAsync(int id);
    Task<OrderDto> CreateAsync(OrderCreateDto dto);
    Task<OrderDto> PurchaseAsync(PurchaseRequestDto dto);
    Task<OrderDto?> UpdateStatusAsync(int id, string status);
    Task<bool> DeleteAsync(int id);
}
