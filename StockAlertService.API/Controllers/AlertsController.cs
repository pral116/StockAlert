using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StockAlertService.API.Dtos;
using StockAlertService.API.Models;
using StockAlertService.API.Repos;

namespace StockAlertService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlertsController : ControllerBase
    {
        private readonly IAlertRepos _repo;
        private readonly IMapper _mapper;

        public AlertsController(IAlertRepos repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet("GetMyAlerts")]
        public ActionResult<GetAlertsDto> GetMyAlerts()
        {
            var alerts = _repo.GetMyAlerts();
            //if (alerts == null) return NotFound();
            return Ok(_mapper.Map<IEnumerable<GetAlertsDto>>(alerts));
        }

        [HttpGet("GetMyAlert/{id}")]
        public ActionResult<GetAlertsDto> GetMyAlert(int id)
        {
            var alert = _repo.GetMyAlert(id);
            if (alert == null) return NotFound();
            return Ok(_mapper.Map<GetAlertsDto>(alert));
        }

        [HttpPost("CreateMyAlert")]
        public ActionResult<GetAlertsDto> CreateMyAlert(CreateAlertDto request)
        {
            var createAlertDto = _mapper.Map<AlertModel>(request);
            _repo.CreateMyAlert(createAlertDto);

            var getAlertDto = _mapper.Map<GetAlertsDto>(createAlertDto);

            return CreatedAtAction(nameof(GetMyAlert), new { Id = getAlertDto.Id }, getAlertDto);
        }
    }
}
