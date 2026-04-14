using DataInsightApp.DTOs;

namespace DataInsightApp.Services
{
    public class SummaryService
    {
        public string BuildSummary(List<CityKpiDto> cityKpi,
            List<CustomerKpiDto> customerKpi,
            List<OutlierDto> outliers,
            List<ShareDto> share,
            List<Trend_MonitorDto> trend)
        {
            var topCity = cityKpi.OrderByDescending(x=> x.TotalRevenue).FirstOrDefault();
            var topCustomer = customerKpi.OrderByDescending(x=> x.TotalRevenue).FirstOrDefault();
            var topShare = share.OrderByDescending(x=> x.Percentage).FirstOrDefault();

            var spikeCount = trend.Count(x=> x.Spike == true);
            var dropCount = trend.Count(x=> x.Alert == true);

            var summary = $@"
Top performing city is {topCity?.City} with total revenue of {topCity?.TotalRevenue}.
Top customer generated {topCustomer?.TotalRevenue} revenue.
Market leader city is {topShare?.City} with {topShare?.Percentage}% share.
There are {outliers.Count} outliers detected in revenue.
There are {spikeCount} spikes and {dropCount} drops observed in the trend.
";

            return summary;
        }
    }
}
