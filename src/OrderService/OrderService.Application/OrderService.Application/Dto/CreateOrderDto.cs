using System.ComponentModel.DataAnnotations;

namespace OrderService.Application.Dto;

public class CreateOrderDto
{
    [Required]
    [MinLength(1)]
    public List<OrderItemDto> Items { get; set; } = [];
}