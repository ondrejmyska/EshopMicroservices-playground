using UserService.Domain;

namespace UserService.Application.Services;

public interface IUserTokenGenerator
{
    string GenerateToken(User user);
}