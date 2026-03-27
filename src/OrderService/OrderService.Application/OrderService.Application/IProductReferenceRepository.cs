using OrderService.Domain;

namespace OrderService.Application;

public interface IProductReferenceRepository
{
    Task<IList<Guid>> GetMissingProductReferenceAsync(IEnumerable<Guid> ids);
    
    Task UpsertProductReferenceAsync(ProductReference productReference);
}