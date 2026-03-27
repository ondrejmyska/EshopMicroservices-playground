namespace ProductService.Domain;

public class Product
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public decimal Price { get; private set; }

    public string Name { get; private set; }

    public string Description { get; private set; }

    private Product()
    {
    }

    public Product(Guid id, decimal price, string name, string description)
    {
        if (price <= 0)
        {
            throw new DomainException("Price must be greater than 0");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Name cannot be empty");
        }

        Price = price;
        Name = name;
        Description = description;
        Id = id;
    }
}