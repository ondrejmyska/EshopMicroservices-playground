using Microsoft.EntityFrameworkCore;
using OrderService.Application;
using OrderService.Domain;

namespace OrderService.Infrastructure;

public class UserReferenceRepository(OrderServiceDbContext dbContext) : IUserReferenceRepository
{
    public async Task<UserReference?> GetUserReferenceAsync(Guid userId)
    {
        return await dbContext.Set<UserReference>().AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
    }

    public async Task UpsertUserReferenceAsync(UserReference userReference)
    {
        var existing = await dbContext.Set<UserReference>().FirstOrDefaultAsync(p => p.Id == userReference.Id);
        if (existing != null)
        {
            existing.SetCreatedAt(userReference.CreatedAt);
            existing.SetFullName(userReference.FullName);
        }
        else
        {
            await dbContext.Set<UserReference>().AddAsync(userReference);
        }

        await dbContext.SaveChangesAsync();
    }
}