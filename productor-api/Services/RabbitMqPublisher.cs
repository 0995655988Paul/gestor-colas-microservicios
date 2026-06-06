using System.Text;
using System.Text.Json;
using ProductorApi.Config;
using ProductorApi.Models;
using RabbitMQ.Client;

namespace ProductorApi.Services;

public class RabbitMqPublisher : IMessagePublisher
{
    private readonly RabbitMqConfig _config;

    public RabbitMqPublisher(RabbitMqConfig config)
    {
        _config = config;
    }

    public void PublicarAlerta(Alerta alerta)
    {
        var factory = new ConnectionFactory
        {
            HostName = _config.HostName,
            UserName = _config.UserName,
            Password = _config.Password
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.QueueDeclare(
            queue: _config.QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        var mensajeJson = JsonSerializer.Serialize(alerta);
        var body = Encoding.UTF8.GetBytes(mensajeJson);

        channel.BasicPublish(
            exchange: "",
            routingKey: _config.QueueName,
            basicProperties: null,
            body: body
        );
    }
}
