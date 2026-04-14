using System.ComponentModel.DataAnnotations;

namespace DataInsightApp.DTOs
{
    public class SalesRecordDto
    {
        public int Id { get; set; }

        [Required]
        public int CustomerID { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public DateTime Date { get; set; }
        [Range(0, double.MaxValue)]
        public decimal Revenue { get; set; }
    }
}
