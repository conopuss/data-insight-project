using DataInsightApp.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace DataInsightApp.Controllers
{
    [ApiController]
    [Route("api/sales")]
    public class SalesApiController : ControllerBase
    {
        private readonly ISalesService _service;
        public SalesApiController(ISalesService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var data = _service.GetSalesRecordDtos();
            return Ok(data);
        }
        [HttpGet("city-kpi")]
        public async Task<IActionResult> CityKPI()
        {
            var data = await _service.CityKpi();
            return Ok(data);
        }

        [HttpGet("cust-kpi")]
        public async Task<IActionResult> CustKPI()
        {
            var data = await _service.CustomerKpi();
            return Ok(data);
        }
        [HttpGet("shares")]
        public async Task<IActionResult> Shares()
        {
            var data = await _service.Share();
            return Ok(data);
        }
        [HttpGet("outliers")]
        public async Task<IActionResult> Outliers()
        {
            var data = await _service.Outliers();
            return Ok(data);
        }
        [HttpGet("trend")]
        public async Task<IActionResult> Trend()
        {
            var data = await _service.Trend();
            return Ok(data);
        }
    }
}
