using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Nomina.Models
{
    public class Department
    {
        [Key]
        public int DeptNo { get; set; }

        [Required, MaxLength(50)]
        public string DeptName { get; set; }

        public ICollection<DeptEmp> DeptEmps { get; set; }
        public ICollection<DeptManager> DeptManagers { get; set; }
    }
}