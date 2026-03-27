using Microsoft.AspNetCore.Mvc;
using UserService.Application.Dto;
using UserService.Application.Services;

namespace UserService.API.Controllers;

[ApiController]
[Route("api/v1/users")]
public class UserController(IUserService userService) : ControllerBase
{
    [HttpPost]
    [Route("create")]
    public async Task<IActionResult> Create([FromBody] CreateUserDto createUserDto)
    {
        await userService.CreateUserAsync(createUserDto);
        return Created();
    }

    [HttpPost]
    [Route("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        return Ok(await userService.LoginAsync(loginDto));
    }
}