using OrderService.Domain;

namespace OrderService.Application;

public interface IOrderRepository
{
    Task<Guid> CreateOrderAsync(Order order);

    Task<ICollection<Order>> GetOrdersAsync(Guid userId);

    Task<Order?> GetOrderAsync(Guid orderId);

    Task SaveChangesAsync();
}