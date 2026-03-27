namespace Shared.Infrastructure.Bus;

public interface IEventListener
{
    public Task SubscribeAsync<TEvent>(string eventName);
}