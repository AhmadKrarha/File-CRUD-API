using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace CustomerCRUDproject.Messaging
{
    public class RabbitMqPublisher : IRabbitMqPublisher
    {
        private readonly IConnection _connection;
        private readonly IChannel _channel;
        private readonly string _exchangeName;

        public RabbitMqPublisher(IConfiguration configuration)
        {
            var hostName = configuration["RabbitMQ:HostName"] ?? "localhost";
            var port = configuration.GetValue<int>("RabbitMQ:Port", 5672);
            var userName = configuration["RabbitMQ:UserName"] ?? "guest";
            var password = configuration["RabbitMQ:Password"] ?? "guest";
            _exchangeName = configuration["RabbitMQ:ExchangeName"] ?? "crm_events";
            var exchangeType = configuration["RabbitMQ:ExchangeType"] ?? "topic";

            var factory = new ConnectionFactory
            {
                HostName = hostName,
                Port = port,
                UserName = userName,
                Password = password
            };

            _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
            _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();

            _channel.ExchangeDeclareAsync(
                exchange: _exchangeName,
                type: exchangeType,
                durable: true,
                autoDelete: false).GetAwaiter().GetResult();
        }

        public void Publish(CrmEventMessage message, string routingKey)
        {
            var json = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(json);

            _channel.BasicPublishAsync(
                exchange: _exchangeName,
                routingKey: routingKey,
                body: body).GetAwaiter().GetResult();
        }

        public void Dispose()
        {
            _channel?.Dispose();
            _connection?.Dispose();
        }
    }
}
