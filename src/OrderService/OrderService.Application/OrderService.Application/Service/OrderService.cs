using OrderService.Application.Dto;
using OrderService.Domain;
using Shared.Application;

namespace OrderService.Application.Service;

public class OrderService(
    IOrderRepository orderRepository,
    IUserReferenceRepository userReferenceRepository,
    IProductReferenceRepository productReferenceRepository) : IOrderService
{
    public async Task<Guid> CreateOrderAsync(Guid userId, CreateOrderDto createOrderDto)
    {
        DtoValidator.Validate(createOrderDto);

        var userReference = await userReferenceRepository.GetUserReferenceAsync(userId);
        if (userReference == null)
        {
            throw new DomainException("User reference not found");
        }

        var missing =
            await productReferenceRepository.GetMissingProductReferenceAsync(
                createOrderDto.Items.Select(dto => dto.ProductId));
        if (missing.Count > 0)
        {
            throw new DomainException($"Product reference(s) {string.Join(", ", missing)} not found");
        }

        var orderId = await orderRepository.CreateOrderAsync(new Order(userId,
            createOrderDto.Items.Select(dto => new OrderItem(dto.ProductId, dto.Quantity, dto.Price)).ToList()));

        await orderRepository.SaveChangesAsync();
        return orderId;
    }

    public async Task<GetOrderDto?> GetOrderAsync(Guid orderId)
    {
        var order = await orderRepository.GetOrderAsync(orderId);
        if (order == null)
        {
            return null;
        }

        return GetOrderDto(order);
    }

    private GetOrderDto GetOrderDto(Order order)
    {
        return new GetOrderDto
        {
            Id = order.Id,
            CreatedAt = order.CreatedAt,
            UserId = order.UserReferenceId,
            StatusDto = MapToDto(order.Status),
            Items = order.Items.Select(item => new OrderItemDto
            {
                Price = item.Price,
                ProductId = item.ProductReferenceId,
                Quantity = item.Quantity
            }).ToList()
        };
    }

    public async Task<ICollection<GetOrderDto>> GetOrdersAsync(Guid userId)
    {
        var orders = await orderRepository.GetOrdersAsync(userId);

        return orders.Select(GetOrderDto).ToList();
    }

    private OrderStatusDto MapToDto(OrderStatus dtoStatus)
    {
        var statusString = dtoStatus.ToString();

        return Enum.TryParse<OrderStatusDto>(statusString, out var domainStatus)
            ? domainStatus
            : OrderStatusDto.Unknown;
    }
}