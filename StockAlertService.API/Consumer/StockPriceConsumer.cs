using MassTransit;
using Microsoft.EntityFrameworkCore;
using StockAlerts.Shared.Contracts;
using StockAlertService.API.Data;

namespace StockAlertService.API.Consumer
{
    public class StockPriceConsumer : IConsumer<StockPriceUpdated>
    {
        private readonly ILogger<StockPriceConsumer> _logger;
        private readonly DataContext _context;

        public StockPriceConsumer(
            ILogger<StockPriceConsumer> logger,
            DataContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task Consume(ConsumeContext<StockPriceUpdated> context)
        {
            var data = context.Message;
            _logger.LogInformation("Received stock price update for {Ticker}: {NewPrice} at {UpdatedAt}",
                data.Ticker, data.NewPrice, data.UpdatedAt);

            var triggeredAlerts = _context.Alerts
                .Where(a => a.Ticker == data.Ticker &&
                            a.IsTriggered == false &&
                            a.TargetPrice <= data.NewPrice
                ).ToListAsync();

            foreach (var alert in triggeredAlerts.Result)
            {
                _logger.LogInformation("Triggering alert {AlertId} for {Ticker} at target price {TargetPrice}",
                    alert.Id, alert.Ticker, alert.TargetPrice);

                alert.IsTriggered = true;
                Console.WriteLine($"Sending email to {alert.UserEmail}");
            }

            if (triggeredAlerts.Result.Count > 0)
            {
                await _context.SaveChangesAsync();
            }
        }
    }
}
