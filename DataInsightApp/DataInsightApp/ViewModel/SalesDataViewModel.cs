using DataInsightApp.DTOs;

namespace DataInsightApp.ViewModel
{
    public class SalesDataViewModel
    {
        public List<CityKpiDto> CityKpi { get; set; }

        public List<CustomerKpiDto> CustomerKpi { get; set; }
        public List<OutlierDto> Outliers { get; set; }
        public List<ShareDto> Share { get; set; }
        public List<Trend_MonitorDto> Trend { get; set; }
        public string City_Chart { get; set; }
        public string Cust_Chart { get; set; }
        public string Outlier_Boxplot { get; set; }
        public string Share_Pie { get; set; }
        public string Revenue_scatter { get; set; }
        public string AIComment { get; set; }
    }
}
