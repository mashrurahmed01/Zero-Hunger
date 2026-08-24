using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BLL.DTOs
{
    public class CreateCollectionRequestDTO
    {
        [Required]
        public string FoodDescription { get; set; }

        [Required, Range(0.01, double.MaxValue)]
        public decimal Quantity { get; set; }

        [Required]
        public DateTime PreserveUntil { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; }
        [Required]
        public DateTime AcceptedAt { get; set; }
        [Required]
        public DateTime CollectedAt { get; set; }
        [Required]
        public DateTime CompletedAt { get; set; }
        [Required]
        public string Status { get; set; }
        

        
    }
}
