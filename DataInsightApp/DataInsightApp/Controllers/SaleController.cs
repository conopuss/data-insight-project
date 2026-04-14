using DataInsightApp.DTOs;
using System.Net.Http;
using System.Text.Json;
using DataInsightApp.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using DataInsightApp.ViewModel;

namespace DataInsightApp.Controllers
{
    public class SaleController : Controller
    {
        private readonly ISalesService _service;
        private readonly ILogger<SaleController> _logger;
        private readonly SummaryService _summaryService;
        private readonly OpenAIService _openAIService;
        
        public SaleController(ISalesService service, ILogger<SaleController> logger, SummaryService summary, OpenAIService openAIService)
        {
            _logger = logger;
            _service = service;
            _summaryService = summary;
            _openAIService = openAIService;
        }
        [HttpGet]
        public IActionResult Index()
        {
            var sales = _service.GetSalesRecordDtos();
            return View(sales);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(SalesRecordDto salesRecordDto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid sales creating attempt.");
                return View(salesRecordDto);
            }
            _service.Create(salesRecordDto);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Update(int id)
        {
            var salesID = _service.GetID_Rep(id);
            return View(salesID);
        }
        [HttpPost]
        public IActionResult Update(int id, SalesRecordDto salesRecordDto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid sales updating attempt.");
                return View(salesRecordDto);
            }
            _service.Update(id,salesRecordDto);
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> DataPython()
        {
            var VM = new SalesDataViewModel
            {
                CustomerKpi = await _service.CustomerKpi(),
                CityKpi = await _service.CityKpi(),
                Outliers = await _service.Outliers(),
                Share = await _service.Share(),
                Trend = await _service.Trend(),
                City_Chart = await _service.City_Chart(),
                Cust_Chart = await _service.Cust_Chart(),
                Outlier_Boxplot = await _service.Outlier_Boxplot(),
                Share_Pie = await _service.Share_Pie(),
                Revenue_scatter = await _service.Revenue_scatter(),
            };          
           
            var summary = _summaryService.BuildSummary(
                VM.CityKpi,
                VM.CustomerKpi,
                VM.Outliers,
                VM.Share,
                VM.Trend);
            VM.AIComment = await _openAIService.GetAIResponse(summary);

            return View(VM);
        }
        
        
    }
}
