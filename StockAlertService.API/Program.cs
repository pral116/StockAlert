using MassTransit;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using StockAlertService.API.Consumer;
using StockAlertService.API.Data;
using StockAlertService.API.Repos;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// New Configuration
builder.Services.AddDbContext<DataContext>(options => options.UseInMemoryDatabase("AlertDatabase"));
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddScoped<IAlertRepos, AlertRepos>();
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<StockPriceConsumer>();
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/");
        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
