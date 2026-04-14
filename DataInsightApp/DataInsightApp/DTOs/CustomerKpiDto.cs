using System.ComponentModel.DataAnnotations;

namespace DataInsightApp.DTOs
{
    public class CustomerKpiDto
    {
        public int CustomerID { get; set; }

        public double TotalRevenue { get; set; }
    }
}
