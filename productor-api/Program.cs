using ProductorApi.Config;
using ProductorApi.Models;
using ProductorApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(new RabbitMqConfig
{
    HostName = Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? "rabbitmq",
    UserName = Environment.GetEnvironmentVariable("RABBITMQ_USER") ?? "guest",
    Password = Environment.GetEnvironmentVariable("RABBITMQ_PASS") ?? "guest",
    QueueName = Environment.GetEnvironmentVariable("RABBITMQ_QUEUE") ?? "alertas_seguridad"
});

builder.Services.AddSingleton<IMessagePublisher, RabbitMqPublisher>();

var app = builder.Build();

app.MapGet("/", () => "Microservicio Productor funcionando correctamente.");

app.MapPost("/alertas", (Alerta alerta, IMessagePublisher publisher) =>
{
    alerta.Fecha = DateTime.Now;
    publisher.PublicarAlerta(alerta);

    return Results.Ok(new
    {
        mensaje = "Alerta enviada correctamente a RabbitMQ",
        alerta
    });
});

app.Run();
