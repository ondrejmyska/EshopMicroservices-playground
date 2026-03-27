namespace Shared.Infrastructure;

public interface IEventBus
{
    Task PublishAsync(string eventName, string payload);
}