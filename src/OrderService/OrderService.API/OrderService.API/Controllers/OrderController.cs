using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Application.Dto;
using OrderService.Application.Service;

namespace OrderService.API.Controllers;

[ApiController]
[Route("api/v1/orders")]
public class OrderController(IOrderService orderService): ControllerBase
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Get()
    {
        var tokenUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                          ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (tokenUserId == null)
            return Unauthorized("UserId not found in token");
        
        var orders = await orderService.GetOrdersAsync(Guid.Parse(tokenUserId));
        return Ok(orders);
    }
    
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Post([FromBody] CreateOrderDto createOrderDto)
    {
        var tokenUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                          ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (tokenUserId == null)
            return Unauthorized("UserId not found in token");
        
        var orderId = await orderService.CreateOrderAsync(Guid.Parse(tokenUserId), createOrderDto);
        return Ok(orderId);
    }
}