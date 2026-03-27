using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductService.Application.Services;

namespace ProductService.API.Controllers;

[ApiController]
[Route("api/v1/productsManagement")]
public class ProductManagementController(IProductService productService) : ControllerBase
{
    // for demo purposes role authorization is not implemented, Role based authorization will be implemented in future
    [Authorize]
    [HttpPost("initializeInstruction")]
    public async Task Initialize()
    {
        await productService.InitializeProductCatalogAsync();
    }
}