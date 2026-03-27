using System.Text.Json;
using Shared.Infrastructure.Repository;

namespace Shared.Infrastructure;

public class OutBoxEventPublisher(IOutboxEventRepository eventRepository) : IEventPublisher
{
    public async Task PublishAsync<TEvent>(TEvent @event)
    {
        var outboxEvent = new OutboxEvent
        {
            Data = JsonSerializer.Serialize(@event),
            Type = typeof(TEvent).Name,
            OccurredOn = DateTime.UtcNow
        };

        await eventRepository.AddAsync(outboxEvent);
        await eventRepository.SaveChangesAsync();
    }
}