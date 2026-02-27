using AutoMapper;
using StockAlertService.API.Dtos;
using StockAlertService.API.Models;

namespace StockAlertService.API.Profiles
{
    public class AlertProfile : Profile
    {
        public AlertProfile()
        {
            CreateMap<AlertModel, GetAlertsDto>();
            CreateMap<CreateAlertDto, AlertModel>();
        }
    }
}
