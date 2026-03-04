using System.ComponentModel.DataAnnotations;


namespace Nomina.Models
{
    public class User
    {
        [Key]
        public int EmpNo { get; set; }
        public Employee Employee { get; set; }

        [Required, MaxLength(100)]
        public string Usuario { get; set; }

        [Required, MaxLength(100)]
        public string Clave { get; set; }

        [Required, MaxLength(50)]
        public string Rol { get; set; }
    }
}