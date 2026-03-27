namespace Shared.Infrastructure.Repository;

public interface IOutboxEventRepository
{
    Task AddAsync(OutboxEvent @event);

    Task<IReadOnlyList<OutboxEvent>> GetPendingEventsAsync(CancellationToken stoppingToken);

    Task MarkAsPublishedAsync(Guid eventId);

    Task SaveChangesAsync();
}