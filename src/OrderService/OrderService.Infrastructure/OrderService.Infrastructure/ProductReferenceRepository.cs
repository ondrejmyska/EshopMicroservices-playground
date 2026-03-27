using Microsoft.EntityFrameworkCore;
using OrderService.Application;
using OrderService.Domain;

namespace OrderService.Infrastructure;

public class ProductReferenceRepository(OrderServiceDbContext dbContext) : IProductReferenceRepository
{
    public async Task<IList<Guid>> GetMissingProductReferenceAsync(IEnumerable<Guid> ids)
    {
        var existingIds = await dbContext.Set<ProductReference>()
            .AsNoTracking()
            .Where(p => ids.Contains(p.Id))
            .Select(p => p.Id)
            .ToListAsync();

        return ids.Except(existingIds).ToList();
    }

    public async Task UpsertProductReferenceAsync(ProductReference productReference)
    {
        var existing = await dbContext.Set<ProductReference>().FirstOrDefaultAsync(p => p.Id == productReference.Id);
        if (existing != null)
        {
            if(existing.CreatedAt < productReference.CreatedAt)
            {
                existing.SetPrice(productReference.Price);
                existing.SetCreatedAt(productReference.CreatedAt);
            }
        }
        else
        {
            await dbContext.Set<ProductReference>().AddAsync(productReference);
        }
        await dbContext.SaveChangesAsync();
    }
}