using DataInsightApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Sqlite;
namespace DataInsightApp.Data
{
    public class ConnectionDB:DbContext
    {
        public ConnectionDB(DbContextOptions<ConnectionDB>options):base(options)
        {
            
        }

        public DbSet<SalesRecord> SalesRecords { get; set; }
    }
}
