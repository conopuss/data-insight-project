using DataInsightApp.DTOs;

namespace DataInsightApp.Services
{
    public interface ISalesService
    {
        List<SalesRecordDto> GetSalesRecordDtos();
        void Create(SalesRecordDto salesRecord);
        SalesRecordDto GetID_Rep(int id);
        void Update(int id,SalesRecordDto salesRecord);
        void Delete(int id);
        Task<List<CityKpiDto>>CityKpi();
        Task<List<CustomerKpiDto>> CustomerKpi();
        Task<List<OutlierDto>> Outliers();
        Task<List<ShareDto>> Share();
        Task<List<Trend_MonitorDto>> Trend();
        Task<string> City_Chart();
        Task<string> Cust_Chart();
        Task<string> Outlier_Boxplot();
        Task<string> Share_Pie();
        Task<string> Revenue_scatter();

    }
}
