using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BLL.DTOs
{
    public class CompleteRequestDTO
    {
        [Required]
        public string Location { get; set; }

        public string? Notes { get; set; }
       
    }
}
