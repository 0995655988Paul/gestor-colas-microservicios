namespace SocConsumidorApi.Config;

public class RabbitMqConfig
{
    public string HostName { get; set; } = "rabbitmq";
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string QueueName { get; set; } = "alertas_seguridad";
}
