using MassTransit;
using PriceWorkerService;
using PriceWorkerService.Workers;

var builder = Host.CreateApplicationBuilder(args);

// Add http client support
builder.Services.AddHttpClient();

// Configure massTransit with rabbitmq
builder.Services.AddMassTransit(
        x =>
        {
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(builder.Configuration["RabbitMQ:Host"] ?? "localhost", "/");
            });
        }
    );

builder.Services.AddHostedService<PriceGeneratorWorker>();

var host = builder.Build();
host.Run();
