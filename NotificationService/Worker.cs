using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using NotificationService.Handlers;
using NotificationService.Models;

namespace NotificationService;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IConfiguration _configuration;
    private readonly CrmEventHandler _eventHandler;

    public Worker(ILogger<Worker> logger, IConfiguration configuration, CrmEventHandler eventHandler)
    {
        _logger = logger;
        _configuration = configuration;
        _eventHandler = eventHandler;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var hostName = _configuration["RabbitMQ:HostName"] ?? "localhost";
        var port = _configuration.GetValue<int>("RabbitMQ:Port", 5672);
        var userName = _configuration["RabbitMQ:UserName"] ?? "guest";
        var password = _configuration["RabbitMQ:Password"] ?? "guest";
        var queueName = _configuration["RabbitMQ:QueueName"] ?? "notification_queue";
        var exchangeName = _configuration["RabbitMQ:ExchangeName"] ?? "crm_events";

        var factory = new ConnectionFactory
        {
            HostName = hostName,
            Port = port,
            UserName = userName,
            Password = password
        };

        IConnection? connection = null;
        IChannel? channel = null;

        try
        {
            _logger.LogInformation("Connecting to RabbitMQ at {Host}:{Port}...", hostName, port);

            connection = await factory.CreateConnectionAsync(stoppingToken);
            channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

            _logger.LogInformation("Connected to RabbitMQ successfully.");

            // Declare the exchange 
            await channel.ExchangeDeclareAsync(
                exchange: exchangeName,
                type: "topic",
                durable: true,
                autoDelete: false,
                cancellationToken: stoppingToken);
            // Declare the queue
            await channel.QueueDeclareAsync(
                queue: queueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                cancellationToken: stoppingToken);

            // Bind queue to exchange with routing key patterns
            var routingKeys = _configuration.GetSection("RabbitMQ:RoutingKeys").Get<string[]>() ?? new string[] { "customer.*", "subscription.*" };

            foreach (var routingKey in routingKeys)
            {
                await channel.QueueBindAsync(
                    queue: queueName,
                    exchange: exchangeName,
                    routingKey: routingKey,
                    cancellationToken: stoppingToken);

                _logger.LogInformation("Bound queue '{Queue}' to exchange '{Exchange}' with routing key '{RoutingKey}'",
                    queueName, exchangeName, routingKey);
            }
            // Set prefetch count process one message at a time)
            await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false, cancellationToken: stoppingToken);

            // Create the consumer
            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (sender, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var json = Encoding.UTF8.GetString(body);

                    _logger.LogInformation("Received message with routing key '{RoutingKey}': {Message}",
                        ea.RoutingKey, json);

                    var message = JsonSerializer.Deserialize<CrmEventMessage>(json);

                    if (message != null)
                    {
                        _eventHandler.Handle(message);
                    }
                    else
                    {
                        _logger.LogWarning("Failed to deserialize message: {Message}", json);
                    }

                    // Acknowledge the message
                    await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing message");
                    // Negative acknowledge — requeue the message
                    await channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: true);
                }
            };

            // Start consuming
            await channel.BasicConsumeAsync(
                queue: queueName,
                autoAck: false,
                consumer: consumer,
                cancellationToken: stoppingToken);

            _logger.LogInformation(" NotificationService is now listening on queue '{Queue}'...", queueName);

            // Keep the worker alive until cancellation is requested
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("NotificationService is shutting down gracefully...");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fatal error in NotificationService worker");
        }
        finally
        {
            if (channel != null)
            {
                await channel.CloseAsync();
                channel.Dispose();
            }
            if (connection != null)
            {
                await connection.CloseAsync();
                connection.Dispose();
            }
            _logger.LogInformation("RabbitMQ connection closed.");
        }
    }
}
