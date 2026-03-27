namespace OrderService.Application.Dto;

public class GetOrderDto
{
    public Guid Id { get; set; }
    
    public Guid UserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public OrderStatusDto StatusDto { get; set; }

    public List<OrderItemDto> Items { get; set; } = [];

}