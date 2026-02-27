using MassTransit;
using MassTransit.Transports;
using PriceWorkerService.Services;
using StockAlerts.Shared.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace PriceWorkerService.Workers
{
    public class PriceGeneratorWorker : BackgroundService
    {
        private readonly ILogger<PriceGeneratorWorker> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _configuration;

        public PriceGeneratorWorker(
            ILogger<PriceGeneratorWorker> logger,
            IServiceScopeFactory scopeFactory,
            IConfiguration configuration)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            string apiKey = _configuration["Finnhub:ApiKey"] ?? "";
            var symbols = _configuration.GetSection("Finnhub:Symbols").Get<string[]>() ?? new[] {"AAPL"};

            _logger.LogInformation($"PriceGeneratorWorker started at: {DateTimeOffset.Now} for {symbols}");

            while (!stoppingToken.IsCancellationRequested)
            {
                using (IServiceScope scope = _scopeFactory.CreateScope())
                {
                    var publishEndpoint = scope.ServiceProvider.GetRequiredService<IPublishEndpoint>();
                    var httpClientFactory = scope.ServiceProvider.GetRequiredService<IHttpClientFactory>();
                    var client  = httpClientFactory.CreateClient();

                    foreach (var symbol in symbols)
                    {
                        try
                        {
                            _logger.LogInformation("Fetching price...");

                            var url = $"https://finnhub.io/api/v1/quote?symbol={symbol}&token={apiKey}";
                            var result = await client.GetFromJsonAsync<FinnhubResponse>(url, stoppingToken);

                            if (result != null && result.c != 0)
                            {
                                var priceMessage = new StockPriceUpdated(
                                    Ticker: symbol,
                                    NewPrice: result.c,
                                    UpdatedAt: DateTime.UtcNow
                                );

                                await publishEndpoint.Publish(priceMessage, stoppingToken);
                                _logger.LogInformation($"PriceUpdated: {priceMessage}");
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error occurred while generating price.");
                        }
                    }
                }

                await Task.Delay(15000, stoppingToken);
            }
        }
    }
}
