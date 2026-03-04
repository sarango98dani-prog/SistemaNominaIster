using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nomina.Models;
using System.Threading.Tasks;
using System.Linq;

namespace Nomina.Controllers
{
    public class DeptManagerController : Controller
    {
        private readonly NominaDbContext _context;

        public DeptManagerController(NominaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
            => View(await _context.DeptManagers.Include(d => d.Employee).Include(d => d.Department).ToListAsync());

        public async Task<IActionResult> Details(int? empNo, int? deptNo)
        {
            if (empNo == null || deptNo == null) return NotFound();
            var deptManager = await _context.DeptManagers
                .Include(d => d.Employee)
                .Include(d => d.Department)
                .FirstOrDefaultAsync(m => m.EmpNo == empNo && m.DeptNo == deptNo);
            if (deptManager == null) return NotFound();
            return View(deptManager);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmpNo,DeptNo,FromDate,ToDate")] DeptManager deptManager)
        {
            if (ModelState.IsValid)
            {
                _context.Add(deptManager);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(deptManager);
        }

        public async Task<IActionResult> Edit(int? empNo, int? deptNo)
        {
            if (empNo == null || deptNo == null) return NotFound();
            var deptManager = await _context.DeptManagers.FindAsync(empNo, deptNo);
            if (deptManager == null) return NotFound();
            return View(deptManager);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int empNo, int deptNo, [Bind("EmpNo,DeptNo,FromDate,ToDate")] DeptManager deptManager)
        {
            if (empNo != deptManager.EmpNo || deptNo != deptManager.DeptNo) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(deptManager);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.DeptManagers.Any(d => d.EmpNo == deptManager.EmpNo && d.DeptNo == deptManager.DeptNo))
                        return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(deptManager);
        }

        public async Task<IActionResult> Delete(int? empNo, int? deptNo)
        {
            if (empNo == null || deptNo == null) return NotFound();
            var deptManager = await _context.DeptManagers
                .Include(d => d.Employee)
                .Include(d => d.Department)
                .FirstOrDefaultAsync(m => m.EmpNo == empNo && m.DeptNo == deptNo);
            if (deptManager == null) return NotFound();
            return View(deptManager);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int empNo, int deptNo)
        {
            var deptManager = await _context.DeptManagers.FindAsync(empNo, deptNo);
            if (deptManager != null)
            {
                _context.DeptManagers.Remove(deptManager);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}