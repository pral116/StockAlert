using System.ComponentModel.DataAnnotations;

namespace StockAlertService.API.Dtos
{
    public class GetAlertsDto
    {
        public int Id { get; set; }

        public string Ticker { get; set; } = string.Empty; // e.g., "AAPL"

        public decimal TargetPrice { get; set; }

        public string UserEmail { get; set; } = string.Empty;

        // This helps us avoid alerting the user 100 times for the same hit
        public bool IsTriggered { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
