using DataInsightApp.Models;

namespace DataInsightApp.Repositories
{
    public interface ISalesRepository
    {
        List<SalesRecord> GetSales();
        void Add(SalesRecord record);
        SalesRecord GetID(int id);
        void Edit(SalesRecord record);
        void Delete(SalesRecord record);
    }
}
