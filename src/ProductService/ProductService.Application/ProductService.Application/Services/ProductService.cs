using ProductService.Domain;
using Shared.Events;
using Shared.Infrastructure;

namespace ProductService.Application.Services;

public class ProductService(IProductRepository productRepository, IEventPublisher eventPublisher) : IProductService
{
    public async Task InitializeProductCatalogAsync()
    {
        if (await productRepository.IsInitializedAsync())
        {
            throw new DomainException("Product catalog is already initialized");
        }

        var created = await productRepository.InitializeProductCatalogAsync();
        foreach (var product in created)
        {
            await eventPublisher.PublishAsync(new ProductCreated(product.Id, product.Price, DateTime.UtcNow));
        }
    }
}