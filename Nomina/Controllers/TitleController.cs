using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nomina.Models;
using System.Threading.Tasks;
using System.Linq;

namespace Nomina.Controllers
{
    public class TitleController : Controller
    {
        private readonly NominaDbContext _context;

        public TitleController(NominaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
            => View(await _context.Titles.Include(t => t.Employee).ToListAsync());

        public async Task<IActionResult> Details(int? empNo, string titleName, DateTime? fromDate)
        {
            if (empNo == null || titleName == null || fromDate == null) return NotFound();
            var title = await _context.Titles
                .Include(t => t.Employee)
                .FirstOrDefaultAsync(m => m.EmpNo == empNo && m.TitleName == titleName && m.FromDate == fromDate);
            if (title == null) return NotFound();
            return View(title);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmpNo,TitleName,FromDate,ToDate")] Title title)
        {
            if (ModelState.IsValid)
            {
                _context.Add(title);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(title);
        }

        public async Task<IActionResult> Edit(int? empNo, string titleName, DateTime? fromDate)
        {
            if (empNo == null || titleName == null || fromDate == null) return NotFound();
            var title = await _context.Titles.FindAsync(empNo, titleName, fromDate);
            if (title == null) return NotFound();
            return View(title);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int empNo, string titleName, DateTime fromDate, [Bind("EmpNo,TitleName,FromDate,ToDate")] Title title)
        {
            if (empNo != title.EmpNo || titleName != title.TitleName || fromDate != title.FromDate) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(title);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Titles.Any(t => t.EmpNo == title.EmpNo && t.TitleName == title.TitleName && t.FromDate == title.FromDate))
                        return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(title);
        }

        public async Task<IActionResult> Delete(int? empNo, string titleName, DateTime? fromDate)
        {
            if (empNo == null || titleName == null || fromDate == null) return NotFound();
            var title = await _context.Titles
                .Include(t => t.Employee)
                .FirstOrDefaultAsync(m => m.EmpNo == empNo && m.TitleName == titleName && m.FromDate == fromDate);
            if (title == null) return NotFound();
            return View(title);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int empNo, string titleName, DateTime fromDate)
        {
            var title = await _context.Titles.FindAsync(empNo, titleName, fromDate);
            if (title != null)
            {
                _context.Titles.Remove(title);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}