using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nomina.Models;
using System.Threading.Tasks;
using System.Linq;

namespace Nomina.Controllers
{
    public class UserController : Controller
    {
        private readonly NominaDbContext _context;

        public UserController(NominaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
            => View(await _context.Users.Include(u => u.Employee).ToListAsync());

        public async Task<IActionResult> Details(int? empNo)
        {
            if (empNo == null) return NotFound();
            var user = await _context.Users
                .Include(u => u.Employee)
                .FirstOrDefaultAsync(m => m.EmpNo == empNo);
            if (user == null) return NotFound();
            return View(user);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmpNo,Usuario,Clave,Rol")] User user)
        {
            if (ModelState.IsValid)
            {
                _context.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        public async Task<IActionResult> Edit(int? empNo)
        {
            if (empNo == null) return NotFound();
            var user = await _context.Users.FindAsync(empNo);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int empNo, [Bind("EmpNo,Usuario,Clave,Rol")] User user)
        {
            if (empNo != user.EmpNo) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(user);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Users.Any(u => u.EmpNo == user.EmpNo))
                        return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        public async Task<IActionResult> Delete(int? empNo)
        {
            if (empNo == null) return NotFound();
            var user = await _context.Users
                .Include(u => u.Employee)
                .FirstOrDefaultAsync(m => m.EmpNo == empNo);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int empNo)
        {
            var user = await _context.Users.FindAsync(empNo);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}