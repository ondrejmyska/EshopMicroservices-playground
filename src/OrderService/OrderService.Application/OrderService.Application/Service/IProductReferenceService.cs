using OrderService.Domain;
using Shared.Events;

namespace OrderService.Application.Service;

public interface IProductReferenceService
{
    Task ImportProductReferenceAsync(ProductCreated productCreated);
}