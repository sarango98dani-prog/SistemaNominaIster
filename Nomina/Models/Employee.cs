using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


    namespace Nomina.Models
    {
        public class Employee
        {
            [Key]
            public int EmpNo { get; set; }

            [Required, MaxLength(50)]
            public string Ci { get; set; }

            [Required]
            public DateTime BirthDate { get; set; }

            [Required, MaxLength(50)]
            public string FirstName { get; set; }

            [Required, MaxLength(50)]
            public string LastName { get; set; }

            [Required]
            public char Gender { get; set; }

            [Required]
            public DateTime HireDate { get; set; }

            [Required, MaxLength(100)]
            public string Correo { get; set; }

            // Relaciones
            public ICollection<DeptEmp> DeptEmps { get; set; }
            public ICollection<DeptManager> DeptManagers { get; set; }
            public ICollection<Title> Titles { get; set; }
            public ICollection<Salary> Salaries { get; set; }
        }
    }
