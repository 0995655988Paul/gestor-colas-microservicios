using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SocConsumidorApi.Config;
using SocConsumidorApi.Models;

namespace SocConsumidorApi.Services;

public class RabbitMqConsumerService : BackgroundService
{
    private readonly RabbitMqConfig _config;
    private readonly IAlertaRepository _repository;

    public RabbitMqConsumerService(RabbitMqConfig config, IAlertaRepository repository)
    {
        _config = config;
        _repository = repository;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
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

                var consumer = new EventingBasicConsumer(channel);

                consumer.Received += (sender, args) =>
                {
                    var body = args.Body.ToArray();
                    var mensajeJson = Encoding.UTF8.GetString(body);

                    var alerta = JsonSerializer.Deserialize<Alerta>(mensajeJson);

                    if (alerta != null)
                    {
                        _repository.GuardarAlerta(alerta);
                        Console.WriteLine($"Alerta consumida y almacenada: {alerta.Mensaje}");
                    }

                    channel.BasicAck(args.DeliveryTag, false);
                };

                channel.BasicConsume(
                    queue: _config.QueueName,
                    autoAck: false,
                    consumer: consumer
                );

                Console.WriteLine("Consumidor SOC conectado a RabbitMQ y esperando mensajes...");

                while (!stoppingToken.IsCancellationRequested)
                {
                    await Task.Delay(1000, stoppingToken);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"No se pudo conectar a RabbitMQ. Reintentando en 5 segundos. Error: {ex.Message}");
                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}
