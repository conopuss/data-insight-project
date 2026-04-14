using DataInsightApp.Data;
using DataInsightApp.Models;

namespace DataInsightApp.Repositories
{
    public class SalesRepository:ISalesRepository
    {
        private readonly ConnectionDB _context;
        public SalesRepository(ConnectionDB context)
        {
            _context = context;
        }

        public void Add(SalesRecord record)
        {
            _context.SalesRecords.Add(record);
            _context.SaveChanges();
        }

        public void Delete(SalesRecord record)
        {
            record.IsActive = false;
            _context.SalesRecords.Update(record);
            _context.SaveChanges();
        }

        public void Edit(SalesRecord record)
        {
            _context.SalesRecords.Update(record);
            _context.SaveChanges();
        }

        public SalesRecord GetID(int id)
        {
            return _context.SalesRecords.FirstOrDefault(s => s.Id == id);
        }

        public List<SalesRecord> GetSales()
        {
            return _context.SalesRecords.ToList();
        }
    }
}
