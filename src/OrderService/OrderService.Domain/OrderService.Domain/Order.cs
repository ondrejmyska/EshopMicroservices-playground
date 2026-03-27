namespace OrderService.Domain;

public class Order
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    //reference to user which is readonly copy of user from USerService 
    public Guid UserReferenceId { get; private set; }

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public OrderStatus Status { get; private set; } = OrderStatus.Pending;

    public List<OrderItem> Items { get; private set; }  = new List<OrderItem>();

    //EF
    private Order(){}
    
    public Order(Guid userReferenceId, List<OrderItem> items)
    {
        if (items.Count == 0)
        {
            throw new DomainException("Order must contain at least one item");
        }

        if (userReferenceId == Guid.Empty)
        {
            throw new DomainException("User reference id cannot be empty");
        }
        
        UserReferenceId = userReferenceId;
        Items = items;
    }
    
    public void AddItem(OrderItem item)
    {
        Items.Add(item);
    }
}