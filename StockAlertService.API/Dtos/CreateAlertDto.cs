using System.ComponentModel.DataAnnotations;

namespace StockAlertService.API.Dtos
{
    public class CreateAlertDto
    {

        [Required]
        public string Ticker { get; set; } = string.Empty; // e.g., "AAPL"

        [Required]
        public decimal TargetPrice { get; set; }

        [Required]
        [EmailAddress]
        public string UserEmail { get; set; } = string.Empty;

        // This helps us avoid alerting the user 100 times for the same hit
        public bool IsTriggered { get; set; } = false;

        //public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
