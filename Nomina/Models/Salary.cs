using System;
using System.ComponentModel.DataAnnotations;


namespace Nomina.Models
{
    public class Salary
    {
        [Key]
        public int EmpNo { get; set; }
        public Employee Employee { get; set; }

        [Required]
        public long SalaryAmount { get; set; }

        [Required]
        public DateTime FromDate { get; set; }

        public DateTime? ToDate { get; set; }
    }
}