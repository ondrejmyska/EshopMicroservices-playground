namespace OrderService.Domain;

public class OrderItem
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid ProductReferenceId { get; private set; }

    public int Quantity { get; private set; }

    public decimal Price { get; private set; }

    public OrderItem(Guid productReferenceId, int quantity, decimal price)
    {
        ProductReferenceId = productReferenceId;
        Quantity = quantity;
        Price = price;
    }
}