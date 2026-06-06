using SocConsumidorApi.Config;
using SocConsumidorApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(new RabbitMqConfig
{
    HostName = Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? "rabbitmq",
    UserName = Environment.GetEnvironmentVariable("RABBITMQ_USER") ?? "guest",
    Password = Environment.GetEnvironmentVariable("RABBITMQ_PASS") ?? "guest",
    QueueName = Environment.GetEnvironmentVariable("RABBITMQ_QUEUE") ?? "alertas_seguridad"
});

builder.Services.AddSingleton<IAlertaRepository, AlertaRepository>();
builder.Services.AddHostedService<RabbitMqConsumerService>();

var app = builder.Build();

var repository = app.Services.GetRequiredService<IAlertaRepository>();
repository.InicializarBaseDatos();

app.MapGet("/", () => "Microservicio SOC consumidor funcionando correctamente.");

app.MapGet("/alertas", (IAlertaRepository repo) =>
{
    var alertas = repo.ObtenerAlertas();
    return Results.Ok(alertas);
});

app.Run();
