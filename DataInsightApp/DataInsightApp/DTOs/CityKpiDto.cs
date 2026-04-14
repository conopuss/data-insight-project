using Microsoft.AspNetCore.Antiforgery;
using System.ComponentModel.DataAnnotations;

namespace DataInsightApp.DTOs
{
    public class CityKpiDto
    {
        public string City { get; set; }

        public int Customers { get; set; }

        public double TotalRevenue { get; set; }

        public double AvgRevenue { get; set; }
    }
}
