using Microsoft.EntityFrameworkCore;
using ProductService.Application;
using ProductService.Domain;

namespace ProductService.Infrastructure;

public class ProductRepository(ProductServiceDbContext context) : IProductRepository
{
    public async Task<IList<Product>> InitializeProductCatalogAsync()
    {
        if (!await context.Products.AnyAsync())
        {
            var products = new List<Product>
            {
                new(Guid.Parse("4215ac62-dfd0-4305-859e-4a0b5e56e532"), 100, "Product 1", "Description 1"),
                new(Guid.Parse("4215ac62-dfd0-4305-859e-4a0b5e56e533"), 200, "Product 2", "Description 2"),
                new(Guid.Parse("4215ac62-dfd0-4305-859e-4a0b5e56e534"), 300, "Product 3", "Description 3")
            };
            await context.Products.AddRangeAsync(products);
            
            await context.SaveChangesAsync();
            return products;
        }

        else
        {
            return new List<Product>(0);
        }
    }

    public async Task<bool> IsInitializedAsync()
    {
        return await context.Products.AnyAsync();
    }
}