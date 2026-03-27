namespace OrderService.Domain;

public class ProductReference
{
    public Guid Id { get; private set; }

    public decimal Price { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private ProductReference()
    {
        
    }
    
    public ProductReference(Guid id, decimal price, DateTime createdAt)
    {
        Id = id;
        Price = price;
        CreatedAt = createdAt;
    }
    
    public void SetPrice(decimal price)
    {
        Price = price;
    }

    public void SetCreatedAt(DateTime createdAt)
    {
        CreatedAt = createdAt;
    }
}