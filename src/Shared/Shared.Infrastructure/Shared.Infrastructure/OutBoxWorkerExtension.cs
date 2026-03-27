using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using Shared.Infrastructure.Bus;
using Shared.Infrastructure.Repository;

namespace Shared.Infrastructure;

public static class OutBoxWorkerExtension
{
    public static void AddRabbitMqPublisher<TOutboxEventRepository>(this IServiceCollection services)
        where TOutboxEventRepository : class, IOutboxEventRepository
    {
        //TODO: configurable, but for testing purposes hardcode
        services.AddSingleton<IConnectionFactory>(new ConnectionFactory
        {
            HostName = "rabbitmq",
            UserName = "guest",
            Password = "guest"
        });

        services.AddSingleton<IEventBus, RabbitMqEventBus>();
        services.AddSingleton<IEventListener, RabbitMqEventListener>();
        services.AddHostedService<OutboxPublisherWorker>();
        services.AddScoped<IEventPublisher, OutBoxEventPublisher>();
        services.AddScoped<IOutboxEventRepository, TOutboxEventRepository>();
    }
}