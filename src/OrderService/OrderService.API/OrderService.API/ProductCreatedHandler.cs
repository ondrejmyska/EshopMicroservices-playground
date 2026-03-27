using OrderService.Application.Service;
using Shared.Events;
using Shared.Infrastructure.Bus;

namespace OrderService.API;

public class ProductCreatedHandler(IProductReferenceService referenceService) : IEventHandler<ProductCreated>
{
    public async Task HandleAsync(ProductCreated @event)
    {
        await referenceService.ImportProductReferenceAsync(@event);
    }
}