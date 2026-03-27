using Microsoft.EntityFrameworkCore;
using UserService.Application;
using UserService.Domain;

namespace UserService.Infrastructure;

public class UserRepository(UserServiceDbContext dbContext) : IUserRepository
{
    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task CreateUserAsync(User user)
    {
        await dbContext.Users.AddAsync(user);
    }

    public void UpdateUser(User user)
    {
        dbContext.Users.Update(user);
    }

    public async Task SaveChangesAsync()
    {
        await dbContext.SaveChangesAsync();
    }
}