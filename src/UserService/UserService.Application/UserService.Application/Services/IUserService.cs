using UserService.Application.Dto;

namespace UserService.Application.Services;

public interface IUserService
{
    Task CreateUserAsync(CreateUserDto createUserDto);
    
    Task<LoginResponseDto> LoginAsync(LoginDto loginDto);
}