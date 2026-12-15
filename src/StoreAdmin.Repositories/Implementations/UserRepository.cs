using Microsoft.EntityFrameworkCore;
using StoreAdmin.Data.Entities;
using StoreAdmin.Repositories.Interfaces;

namespace StoreAdmin.Repositories.Implementations;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    public async Task<User?> GetByUsernameAsync(string username) =>
        await _dbSet.FirstOrDefaultAsync(u => u.Username == username);
}
