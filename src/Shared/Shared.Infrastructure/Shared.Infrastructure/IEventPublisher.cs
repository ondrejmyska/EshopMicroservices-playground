namespace Shared.Infrastructure;

public interface IEventPublisher
{
    Task PublishAsync<TEvent>(TEvent @event);
}