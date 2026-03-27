using OrderService.Application.Dto;

namespace OrderService.Application.Service;

public interface IOrderService
{
    Task<Guid> CreateOrderAsync(Guid userId, CreateOrderDto createOrderDto);
    
    Task<GetOrderDto?> GetOrderAsync(Guid orderId);
    
    Task<ICollection<GetOrderDto>> GetOrdersAsync(Guid userId);
}