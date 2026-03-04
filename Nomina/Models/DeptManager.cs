using System;
using System.ComponentModel.DataAnnotations;

namespace Nomina.Models
{
    public class DeptManager
    {
        [Key]
        public int EmpNo { get; set; }
        public Employee Employee { get; set; }

        [Key]
        public int DeptNo { get; set; }
        public Department Department { get; set; }

        [Required]
        public DateTime FromDate { get; set; }

        public DateTime? ToDate { get; set; }
    }
}