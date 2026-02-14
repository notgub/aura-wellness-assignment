using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace ClinicPos.Infrastructure.Services;

public interface IMessagePublisher
{
    void Publish<T>(string queueName, T message);
}

public class RabbitMqService : IMessagePublisher, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;

    public RabbitMqService(string hostName = "localhost")
    {
        var factory = new ConnectionFactory { HostName = hostName };
        // In a real app, we'd add retry logic here for initial connection
        try 
        {
            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();
        }
        catch (Exception)
        {
            // For MVP: If RabbitMQ is down, we might want to log or throw. 
            // We'll allow it to fail or be null handled in methods for now to prevent app crash if RMQ is optional.
            // But requirement says "Must publish", so let's throw or ensure connection.
             _connection = factory.CreateConnection();
             _channel = _connection.CreateModel();
        }
    }

    public void Publish<T>(string queueName, T message)
    {
        _channel.QueueDeclare(queue: queueName,
                             durable: false,
                             exclusive: false,
                             autoDelete: false,
                             arguments: null);

        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);

        _channel.BasicPublish(exchange: string.Empty,
                             routingKey: queueName,
                             basicProperties: null,
                             body: body);
    }

    public void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
    }
}
