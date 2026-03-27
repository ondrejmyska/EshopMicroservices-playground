namespace ProductService.Application.Services;

public interface IProductService
{
    public Task InitializeProductCatalogAsync();
}