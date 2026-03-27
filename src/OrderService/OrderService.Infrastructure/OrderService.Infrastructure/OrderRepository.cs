using Microsoft.EntityFrameworkCore;
using OrderService.Application;
using OrderService.Domain;

namespace OrderService.Infrastructure;

public class OrderRepository(OrderServiceDbContext dbContext) : IOrderRepository
{
    public async Task<Guid> CreateOrderAsync(Order order)
    {
        await dbContext.AddAsync(order);
        return order.Id;
    }

    public async Task<ICollection<Order>> GetOrdersAsync(Guid userId)
    {
        return await dbContext.Set<Order>().AsNoTracking().Include(o => o.Items).Where(x => x.UserReferenceId == userId)
            .ToListAsync();
    }

    public Task<Order?> GetOrderAsync(Guid orderId)
    {
        return dbContext.Set<Order>().FirstOrDefaultAsync(x => x.Id == orderId);
    }

    public async Task SaveChangesAsync()
    {
        await dbContext.SaveChangesAsync();
    }
}