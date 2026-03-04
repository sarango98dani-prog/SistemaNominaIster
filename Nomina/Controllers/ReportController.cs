using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nomina.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Nomina.Controllers
{
    public class ReportController : Controller
    {
        private readonly NominaDbContext _context;

        public ReportController(NominaDbContext context)
        {
            _context = context;
        }

        // Nómina vigente por departamento
        public async Task<IActionResult> PayrollByDepartment(int? deptNo, DateTime? date)
        {
            var queryDate = date ?? DateTime.Today;
            var payroll = await _context.Salaries
                .Include(s => s.Employee)
                .Where(s => (!deptNo.HasValue || s.Employee.DeptEmps.Any(de => de.DeptNo == deptNo && de.FromDate <= queryDate && (de.ToDate == null || de.ToDate >= queryDate)))
                            && s.FromDate <= queryDate && (s.ToDate == null || s.ToDate >= queryDate))
                .ToListAsync();

            ViewBag.Departments = await _context.Departments.ToListAsync();
            ViewBag.SelectedDeptNo = deptNo;
            ViewBag.SelectedDate = queryDate;
            return View(payroll);
        }

        // Cambios salariales en un rango de fechas
        public async Task<IActionResult> SalaryChanges(DateTime? from, DateTime? to)
        {
            var start = from ?? DateTime.Today.AddMonths(-1);
            var end = to ?? DateTime.Today;
            var changes = await _context.LogAuditoriaSalarios
                .Include(l => l.Employee)
                .Where(l => l.FechaActualizacion >= start && l.FechaActualizacion <= end)
                .OrderByDescending(l => l.FechaActualizacion)
                .ToListAsync();

            ViewBag.From = start;
            ViewBag.To = end;
            return View(changes);
        }

        // Estructura organizacional (dept → manager → empleados)
        public async Task<IActionResult> OrganizationStructure()
        {
            var departments = await _context.Departments
                .Include(d => d.DeptManagers)
                .Include(d => d.DeptEmps)
                .ThenInclude(de => de.Employee)
                .ToListAsync();

            return View(departments);
        }
    }
}