using DataInsightApp.DTOs;
using DataInsightApp.Models;
using DataInsightApp.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace DataInsightApp.Services
{
    public class SalesService:ISalesService
    {
        private readonly ISalesRepository _repository;
        private readonly ILogger<SalesService> _logger;
        public SalesService(ISalesRepository repository, ILogger<SalesService> logger)
        {
            _logger = logger;
            _repository = repository;
        }

        public void Create(SalesRecordDto salesRecord)
        {
            var sale = new SalesRecord
            {
                CustomerID = salesRecord.CustomerID,
                Date = salesRecord.Date,
                City = salesRecord.City,
                Revenue = salesRecord.Revenue,
            };

            _logger.LogInformation("Creating new sale data");
            _repository.Add(sale);

        }

        public void Delete(int id)
        {
            var record = _repository.GetID(id);
            record.IsActive = false;

            _logger.LogInformation("Sale data record with id {saleID} is soft deleted.", id);
            _repository.Delete(record);
        }

        public SalesRecordDto GetID_Rep(int id)
        {
            var salesID = _repository.GetID(id);
            return new SalesRecordDto
            {
                Id = salesID.Id,
                CustomerID = salesID.CustomerID,
                Date = salesID.Date,
                City = salesID.City,
                Revenue = salesID.Revenue,
            };
        }

        public List<SalesRecordDto> GetSalesRecordDtos()
        {
           var sales = _repository.GetSales();
                return sales.Where(s=> s.IsActive).Select(s => new SalesRecordDto
                {
                    Id = s.Id,
                    CustomerID = s.CustomerID,
                    Date = s.Date,
                    City = s.City,
                    Revenue = s.Revenue,
                }).ToList();
            

        }

        public void Update(int id, SalesRecordDto salesRecord)
        {
            var saleID = _repository.GetID(id);
            saleID.CustomerID = salesRecord.CustomerID;
            saleID.Date = salesRecord.Date;
            saleID.City = salesRecord.City;
            saleID.Revenue = salesRecord.Revenue;

            _logger.LogInformation("Updating a sale data with id {saleID}", id);
            _repository.Edit(saleID);
        }

        HttpClient client = new HttpClient();
        public async Task<List<CityKpiDto>>CityKpi()
        {
           
            var response = await client.GetStringAsync("http://127.0.0.1:8000/city-kpi");
            var data = JsonSerializer.Deserialize<List<CityKpiDto>>(response);
            
            return data;
        }
        public async Task<List<CustomerKpiDto>> CustomerKpi()
        {
            var response = await client.GetStringAsync("http://127.0.0.1:8000/cust-kpi");
            var data = JsonSerializer.Deserialize<List<CustomerKpiDto>>(response);
            return data;
        }

        public async Task<List<OutlierDto>>Outliers()
        {
            var response = await client.GetStringAsync("http://127.0.0.1:8000/outlier");
            var data = JsonSerializer.Deserialize<List<OutlierDto>>(response);
            return data;
        }

        public async Task<List<ShareDto>> Share()
        {
            var response = await client.GetStringAsync("http://127.0.0.1:8000/share");
            var data = JsonSerializer.Deserialize<List<ShareDto>>(response);
            return data;
        }
        public async Task<List<Trend_MonitorDto>> Trend()
        {
            var response = await client.GetStringAsync("http://127.0.0.1:8000/trend-monitor");
            var data = JsonSerializer.Deserialize<List<Trend_MonitorDto>>(response);
            return data;
        }

        public async Task<string> City_Chart()
        {
            var bytes = await client.GetByteArrayAsync("http://127.0.0.1:8000/city-chart");


            return Convert.ToBase64String(bytes);
        }
        public async Task<string> Cust_Chart()
        {
            var bytes = await client.GetByteArrayAsync("http://127.0.0.1:8000/cust-chart");
            return Convert.ToBase64String(bytes);
        }
        public async Task<string> Outlier_Boxplot()
        {
            var bytes = await client.GetByteArrayAsync("http://127.0.0.1:8000/outlier-boxplot");
            return Convert.ToBase64String(bytes);
        }
        public async Task<string> Share_Pie()
        {
            var bytes = await client.GetByteArrayAsync("http://127.0.0.1:8000/share-pie");
            return Convert.ToBase64String(bytes);
        }
        public async Task<string> Revenue_scatter()
        {
            var bytes = await client.GetByteArrayAsync("http://127.0.0.1:8000/revenue-scatter");
            return Convert.ToBase64String(bytes);
        }
    }
}

