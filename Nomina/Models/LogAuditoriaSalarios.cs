using System;
using System.ComponentModel.DataAnnotations;


namespace Nomina.Models {

    public class LogAuditoriaSalarios
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Usuario { get; set; }

        [Required]
        public DateTime FechaActualizacion { get; set; }

        [Required, MaxLength(250)]
        public string DetalleCambio { get; set; }

        [Required]
        public long Salario { get; set; }

        [Required]
        public int EmpNo { get; set; }
        public Employee Employee { get; set; }
    }



}