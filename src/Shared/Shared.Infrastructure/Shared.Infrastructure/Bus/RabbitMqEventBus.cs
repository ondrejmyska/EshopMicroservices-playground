using System.Text;
using RabbitMQ.Client;

namespace Shared.Infrastructure.Bus;

public class RabbitMqEventBus(IConnectionFactory connectionFactory) : IEventBus
{
    private readonly Lazy<Task<IConnection>> _connectionLazy = new(() =>
        connectionFactory.CreateConnectionAsync());

    public async Task PublishAsync(string eventName, string payload)
    {
        await using var channel = await (await _connectionLazy.Value).CreateChannelAsync();
        await channel.ExchangeDeclareAsync(eventName, ExchangeType.Fanout, true);

        var body = Encoding.UTF8.GetBytes(payload);

        var props = new BasicProperties
        {
            Persistent = true
        };

        await channel.BasicPublishAsync(eventName, "",
            mandatory: true, basicProperties: props, body: body);
    }
}