using Microsoft.EntityFrameworkCore;
using StoreAdmin.Data.Entities;
using StoreAdmin.Repositories.Interfaces;

namespace StoreAdmin.Repositories.Implementations;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context) { }

    public override async Task<Category?> GetByIdAsync(int id) =>
        await _dbSet.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);

    public override async Task<IEnumerable<Category>> GetAllAsync() =>
        await _dbSet.Include(c => c.Products).ToListAsync();

    public async Task<bool> ExistsAsync(int id) =>
        await _dbSet.AnyAsync(c => c.Id == id);
}
