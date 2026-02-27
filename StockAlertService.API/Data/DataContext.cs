using Microsoft.EntityFrameworkCore;
using StockAlertService.API.Models;

namespace StockAlertService.API.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }
        public DbSet<AlertModel> Alerts { get; set; }
    }
}
