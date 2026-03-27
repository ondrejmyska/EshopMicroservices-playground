using Microsoft.EntityFrameworkCore;

namespace Shared.Infrastructure.Repository;

public class OutboxEventRepositoryBase<TDbContext>(TDbContext dbContext) : IOutboxEventRepository
    where TDbContext : DbContext
{
    private const int BatchSize = 100;
    
    public async Task AddAsync(OutboxEvent @event)
    {
        await dbContext.Set<OutboxEvent>().AddAsync(@event);
    }

    public virtual async Task<IReadOnlyList<OutboxEvent>> GetPendingEventsAsync(CancellationToken stoppingToken)
    {
        return await dbContext.Set<OutboxEvent>()
            .AsNoTracking()
            .Where(e => !e.Processed)
            .OrderBy(x => x.OccurredOn)
            .Take(BatchSize)
            .ToListAsync(stoppingToken);
    }

    public virtual async Task MarkAsPublishedAsync(Guid eventId)
    {
        var @event = await dbContext.Set<OutboxEvent>().FirstOrDefaultAsync(e => e.Id == eventId);
        if (@event != null)
        {
            @event.Processed = true;
            //await dbContext.SaveChangesAsync();
        }
    }

    public virtual async Task SaveChangesAsync()
    {
        await dbContext.SaveChangesAsync();
    }
}