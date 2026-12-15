using StoreAdmin.Data.Entities;

namespace StoreAdmin.Repositories.Interfaces;

public interface ICategoryRepository : IRepository<Category>
{
    Task<bool> ExistsAsync(int id);
}
