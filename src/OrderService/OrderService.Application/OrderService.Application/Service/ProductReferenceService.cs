using Microsoft.Extensions.Logging;
using OrderService.Domain;
using Shared.Events;

namespace OrderService.Application.Service;

public class ProductReferenceService(IProductReferenceRepository repository, ILogger<ProductReferenceService> logger)
    : IProductReferenceService
{
    public async Task ImportProductReferenceAsync(ProductCreated productCreated)
    {
        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("Importing product reference id: {ProductReferenceId}", productCreated.ProductId);
        }

        var domain = new ProductReference(productCreated.ProductId, productCreated.Price, productCreated.CreatedAt);

        await repository.UpsertProductReferenceAsync(domain);
    }
}