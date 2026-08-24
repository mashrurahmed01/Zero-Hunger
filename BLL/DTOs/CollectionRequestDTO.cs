using System;
using System.ComponentModel.DataAnnotations;

namespace BLL.DTOs
{
    public class CollectionRequestDTO
    {
        public int Id { get; set; }
        public int RestaurantId { get; set; }
        public int? EmployeeId { get; set; }

        [Required]
        public string FoodDescription { get; set; }

        [Required]
        public decimal Quantity { get; set; }

        [Required]
        public DateTime PreserveUntil { get; set; }

        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? AcceptedAt { get; set; }
        public DateTime? CollectedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        public string RestaurantName { get; set; }
        public string EmployeeName { get; set; }
        public string DistributionLocation { get; set; }
    }
}