using StoreAdmin.Data.Entities;

namespace StoreAdmin.Repositories.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetByIdWithItemsAsync(int id);
}
