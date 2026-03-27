using System.Text;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Shared.Infrastructure.Bus;

public class RabbitMqEventListener
    : IEventListener
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Lazy<Task<IConnection>> _connectionLazy;

    public RabbitMqEventListener(IConnectionFactory connectionFactory, IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _connectionLazy = new Lazy<Task<IConnection>>(() =>
            CreateConnectionWithRetryAsync(connectionFactory));
    }

    public async Task SubscribeAsync<TEvent>(string eventName)
    {
        var connection = await _connectionLazy.Value;
        var channel = await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(eventName, ExchangeType.Fanout, durable: true);
        var queueName = await channel.QueueDeclareAsync("", durable: true, exclusive: false, autoDelete: true);
        await channel.QueueBindAsync(queueName.QueueName, eventName, "");

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (sender, ea) =>
        {
            var body = ea.Body.ToArray();
            var messageJson = Encoding.UTF8.GetString(body);
            var @event = System.Text.Json.JsonSerializer.Deserialize<TEvent>(messageJson);

            using var scope = _serviceProvider.CreateScope();
            var handlers = scope.ServiceProvider.GetServices<IEventHandler<TEvent>>();
            foreach (var handler in handlers)
            {
                await handler.HandleAsync(@event);
            }

            await channel.BasicAckAsync(ea.DeliveryTag, false);
        };

        await channel.BasicConsumeAsync(queueName.QueueName, autoAck: false, consumer: consumer);
    }

    private async Task<IConnection> CreateConnectionWithRetryAsync(IConnectionFactory connectionFactory)
    {
        var retryCount = 0;
        var maxCount = 5;

        while (retryCount < maxCount)
        {
            try
            {
                return await connectionFactory.CreateConnectionAsync();
            }
            catch (Exception ex)
            {
                retryCount++;
                Console.WriteLine($"RabbitMQ not available, retry {retryCount}: {ex.Message}");
                await Task.Delay(TimeSpan.FromSeconds(5));
            }
        }

        throw new Exception($"RabbitMQ not available after {maxCount} retries");
    }
}