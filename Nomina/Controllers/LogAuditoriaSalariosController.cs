using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nomina.Models;
using System.Threading.Tasks;
using System.Linq;

namespace Nomina.Controllers
{
    public class LogAuditoriaSalariosController : Controller
    {
        private readonly NominaDbContext _context;

        public LogAuditoriaSalariosController(NominaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
            => View(await _context.LogAuditoriaSalarios.Include(l => l.Employee).ToListAsync());

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var log = await _context.LogAuditoriaSalarios
                .Include(l => l.Employee)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (log == null) return NotFound();
            return View(log);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Usuario,FechaActualizacion,DetalleCambio,Salario,EmpNo")] LogAuditoriaSalarios log)
        {
            if (ModelState.IsValid)
            {
                _context.Add(log);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(log);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var log = await _context.LogAuditoriaSalarios.FindAsync(id);
            if (log == null) return NotFound();
            return View(log);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Usuario,FechaActualizacion,DetalleCambio,Salario,EmpNo")] LogAuditoriaSalarios log)
        {
            if (id != log.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(log);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.LogAuditoriaSalarios.Any(l => l.Id == log.Id))
                        return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(log);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var log = await _context.LogAuditoriaSalarios
                .Include(l => l.Employee)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (log == null) return NotFound();
            return View(log);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var log = await _context.LogAuditoriaSalarios.FindAsync(id);
            if (log != null)
            {
                _context.LogAuditoriaSalarios.Remove(log);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}