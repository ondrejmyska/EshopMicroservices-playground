using Shared.Events;
using Shared.Infrastructure.Bus;

namespace OrderService.API;

public class EventListenerWorker(IEventListener eventListener) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        //should be generic registration, but for demo purposes it is not
        await eventListener.SubscribeAsync<UserCreated>("UserCreated");
        await eventListener.SubscribeAsync<ProductCreated>("ProductCreated");

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}