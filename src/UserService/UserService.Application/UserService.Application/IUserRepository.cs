using UserService.Domain;

namespace UserService.Application;

public interface IUserRepository
{
    Task<User?> GetUserByEmailAsync(string email);
    Task CreateUserAsync(User user);
    void UpdateUser(User user);
    Task SaveChangesAsync();
}