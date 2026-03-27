using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shared.Infrastructure.Repository;

namespace Shared.Infrastructure;

public class OutboxPublisherWorker(
    IServiceScopeFactory scopeFactory,
    IEventBus eventBus)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            //must be scoped, because of the outbox event repository is scoped and OutboxPublisherWorker is singleton
            using var scope = scopeFactory.CreateScope();
            var outboxEventRepository = scope.ServiceProvider.GetService<IOutboxEventRepository>()!;

            var unprocessedEvents = await outboxEventRepository.GetPendingEventsAsync(stoppingToken);

            foreach (var unprocessedEvent in unprocessedEvents)
            {
                await eventBus.PublishAsync(unprocessedEvent.Type, unprocessedEvent.Data);
                await outboxEventRepository.MarkAsPublishedAsync(unprocessedEvent.Id);
            }

            await outboxEventRepository.SaveChangesAsync();

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}