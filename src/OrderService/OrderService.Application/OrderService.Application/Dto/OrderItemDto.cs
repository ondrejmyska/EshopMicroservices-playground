using System.ComponentModel.DataAnnotations;

namespace OrderService.Application.Dto;

public class OrderItemDto
{
    [Required]
    public Guid ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
    
    [Required]
    public decimal Price { get; set; }
}