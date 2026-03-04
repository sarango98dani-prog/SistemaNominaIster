using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nomina.Models;
using System.Threading.Tasks;
using System.Linq;

namespace Nomina.Controllers
{
    public class DeptEmpController : Controller
    {
        private readonly NominaDbContext _context;

        public DeptEmpController(NominaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
            => View(await _context.DeptEmps.Include(d => d.Employee).Include(d => d.Department).ToListAsync());

        public async Task<IActionResult> Details(int? empNo, int? deptNo)
        {
            if (empNo == null || deptNo == null) return NotFound();
            var deptEmp = await _context.DeptEmps
                .Include(d => d.Employee)
                .Include(d => d.Department)
                .FirstOrDefaultAsync(m => m.EmpNo == empNo && m.DeptNo == deptNo);
            if (deptEmp == null) return NotFound();
            return View(deptEmp);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmpNo,DeptNo,FromDate,ToDate")] DeptEmp deptEmp)
        {
            if (ModelState.IsValid)
            {
                _context.Add(deptEmp);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(deptEmp);
        }

        public async Task<IActionResult> Edit(int? empNo, int? deptNo)
        {
            if (empNo == null || deptNo == null) return NotFound();
            var deptEmp = await _context.DeptEmps.FindAsync(empNo, deptNo);
            if (deptEmp == null) return NotFound();
            return View(deptEmp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int empNo, int deptNo, [Bind("EmpNo,DeptNo,FromDate,ToDate")] DeptEmp deptEmp)
        {
            if (empNo != deptEmp.EmpNo || deptNo != deptEmp.DeptNo) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(deptEmp);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.DeptEmps.Any(d => d.EmpNo == deptEmp.EmpNo && d.DeptNo == deptEmp.DeptNo))
                        return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(deptEmp);
        }

        public async Task<IActionResult> Delete(int? empNo, int? deptNo)
        {
            if (empNo == null || deptNo == null) return NotFound();
            var deptEmp = await _context.DeptEmps
                .Include(d => d.Employee)
                .Include(d => d.Department)
                .FirstOrDefaultAsync(m => m.EmpNo == empNo && m.DeptNo == deptNo);
            if (deptEmp == null) return NotFound();
            return View(deptEmp);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int empNo, int deptNo)
        {
            var deptEmp = await _context.DeptEmps.FindAsync(empNo, deptNo);
            if (deptEmp != null)
            {
                _context.DeptEmps.Remove(deptEmp);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}