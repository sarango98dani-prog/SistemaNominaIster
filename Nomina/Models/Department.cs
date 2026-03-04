using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Nomina.Models
{
    public class Department
    {
        [Key]
        public int DeptNo { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(50)]
        [Display(Name = "Nombre del Departamento")]
        public string DeptName { get; set; }

        public ICollection<DeptEmp> DeptEmps { get; set; } = new List<DeptEmp>();
        public ICollection<DeptManager> DeptManagers { get; set; } = new List<DeptManager>();
    }
}