using Microsoft.EntityFrameworkCore;
using StoreAdmin.Data.Entities;
using StoreAdmin.Repositories.Interfaces;

namespace StoreAdmin.Repositories.Implementations;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext context) : base(context) { }

    public override async Task<IEnumerable<Order>> GetAllAsync() =>
        await _dbSet.Include(o => o.User).OrderByDescending(o => o.OrderDate).ToListAsync();

    public async Task<Order?> GetByIdWithItemsAsync(int id) =>
        await _dbSet
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
}
