using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BLL.DTOs
{
    public class AssignEmployeeDTO
    {
        [Required] 
        public int EmployeeId { get; set; }
    }
}
