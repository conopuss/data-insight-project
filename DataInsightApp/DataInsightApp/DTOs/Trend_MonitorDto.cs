namespace DataInsightApp.DTOs
{
    public class Trend_MonitorDto
    {
        public int CustomerID { get; set; }
        public string City { get; set; }
        public DateTime Date { get; set; }
        public decimal Revenue { get; set; }
        public decimal? Previous { get; set; }
        public bool Alert { get; set; }
        public bool Spike { get; set; }
    }
}
