using ProductService.Domain;

namespace ProductService.Application;

public interface IProductRepository
{
    public Task<IList<Product>> InitializeProductCatalogAsync();

    public Task<bool> IsInitializedAsync();
}