using StoreAdmin.Data.Entities;

namespace StoreAdmin.Repositories.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByUsernameAsync(string username);
}
