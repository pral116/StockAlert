using StockAlertService.API.Data;
using StockAlertService.API.Models;

namespace StockAlertService.API.Repos
{
    public class AlertRepos : IAlertRepos
    {
        private readonly DataContext _context;

        public AlertRepos(DataContext context)
        {
            _context = context;
        }

        public void CreateMyAlert(AlertModel alert)
        {
            if (alert == null)
            {
                throw new ArgumentNullException(nameof(alert));
            }
            _context.Alerts.Add(alert);
            _context.SaveChanges();
        }

        public AlertModel GetMyAlert(int id)
        {
            return _context.Alerts.FirstOrDefault(x => x.Id == id);
        }

        public IEnumerable<AlertModel> GetMyAlerts()
        {
            return _context.Alerts.ToList();
        }
    }
}
