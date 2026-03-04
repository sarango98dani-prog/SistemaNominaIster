using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nomina.Models;
using System.Threading.Tasks;
using System.Linq;

namespace Nomina.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly NominaDbContext _context;

        public DepartmentController(NominaDbContext context)
        {
            _context = context;
        }

        // LISTA ORDENADA
        public async Task<IActionResult> Index()
        {
            var departments = await _context.Departments
                                            .OrderBy(d => d.DeptName)
                                            .ToListAsync();
            return View(departments);
        }

        // DETALLES
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var department = await _context.Departments
                                           .FirstOrDefaultAsync(d => d.DeptNo == id);

            if (department == null)
                return NotFound();

            return View(department);
        }

        // CREATE GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DeptNo,DeptName")] Department department)
        {
            if (!ModelState.IsValid)
                return View(department);

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // EDIT GET
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var department = await _context.Departments.FindAsync(id);

            if (department == null)
                return NotFound();

            return View(department);
        }

        // EDIT POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DeptNo,DeptName")] Department department)
        {
            if (id != department.DeptNo)
                return NotFound();

            if (!ModelState.IsValid)
                return View(department);

            try
            {
                _context.Update(department);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Departments.Any(d => d.DeptNo == department.DeptNo))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // DELETE GET
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var department = await _context.Departments
                                           .FirstOrDefaultAsync(d => d.DeptNo == id);

            if (department == null)
                return NotFound();

            return View(department);
        }

        // DELETE POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var department = await _context.Departments.FindAsync(id);

            if (department == null)
                return NotFound();

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}