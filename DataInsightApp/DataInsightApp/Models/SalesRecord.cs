namespace DataInsightApp.Models
{
    public class SalesRecord
    {
        public int Id { get; set; }
        public int CustomerID { get; set; }
        public string City { get; set; }
        public DateTime Date { get; set; }
        public decimal Revenue { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
