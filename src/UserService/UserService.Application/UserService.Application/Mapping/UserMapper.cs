using UserService.Application.Dto;
using UserService.Domain;

namespace UserService.Application.Mapping;

public static class UserMapper
{
    public static LoginResponseDto MapToDto(this User entity)
    {
        return new LoginResponseDto();
    }
}