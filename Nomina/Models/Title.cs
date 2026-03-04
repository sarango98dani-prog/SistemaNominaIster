using System;
using System.ComponentModel.DataAnnotations;


namespace Nomina.Models
{
    public class Title
    {
        [Key]
        public int EmpNo { get; set; }
        public Employee Employee { get; set; }

        [Required, MaxLength(50)]
        public string TitleName { get; set; }

        [Required]
        public DateTime FromDate { get; set; }

        public DateTime? ToDate { get; set; }
    }
}