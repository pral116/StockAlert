using StockAlertService.API.Dtos;
using StockAlertService.API.Models;

namespace StockAlertService.API.Repos
{
    public interface IAlertRepos
    {
        IEnumerable<AlertModel> GetMyAlerts();
        AlertModel GetMyAlert(int id);
        void CreateMyAlert(AlertModel alert);
    }
}
