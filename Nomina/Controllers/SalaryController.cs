using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nomina.Models;
using System.Threading.Tasks;
using System.Linq;

namespace Nomina.Controllers
{
    public class SalaryController : Controller
    {
        private readonly NominaDbContext _context;

        public SalaryController(NominaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
            => View(await _context.Salaries.Include(s => s.Employee).ToListAsync());

        public async Task<IActionResult> Details(int? empNo, DateTime? fromDate)
        {
            if (empNo == null || fromDate == null) return NotFound();
            var salary = await _context.Salaries
                .Include(s => s.Employee)
                .FirstOrDefaultAsync(m => m.EmpNo == empNo && m.FromDate == fromDate);
            if (salary == null) return NotFound();
            return View(salary);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmpNo,SalaryAmount,FromDate,ToDate")] Salary salary)
        {
            if (ModelState.IsValid)
            {
                _context.Add(salary);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(salary);
        }

        public async Task<IActionResult> Edit(int? empNo, DateTime? fromDate)
        {
            if (empNo == null || fromDate == null) return NotFound();
            var salary = await _context.Salaries.FindAsync(empNo, fromDate);
            if (salary == null) return NotFound();
            return View(salary);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int empNo, DateTime fromDate, [Bind("EmpNo,SalaryAmount,FromDate,ToDate")] Salary salary)
        {
            if (empNo != salary.EmpNo || fromDate != salary.FromDate) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(salary);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Salaries.Any(s => s.EmpNo == salary.EmpNo && s.FromDate == salary.FromDate))
                        return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(salary);
        }

        public async Task<IActionResult> Delete(int? empNo, DateTime? fromDate)
        {
            if (empNo == null || fromDate == null) return NotFound();
            var salary = await _context.Salaries
                .Include(s => s.Employee)
                .FirstOrDefaultAsync(m => m.EmpNo == empNo && m.FromDate == fromDate);
            if (salary == null) return NotFound();
            return View(salary);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int empNo, DateTime fromDate)
        {
            var salary = await _context.Salaries.FindAsync(empNo, fromDate);
            if (salary != null)
            {
                _context.Salaries.Remove(salary);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}