using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StXavier.Data;

namespace StXavier.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminAdmissionController : Controller
    {
        private readonly SchoolDbContext _context;
        public AdminAdmissionController(SchoolDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var list = await _context.AdmissionApplications
                .OrderByDescending(x => x.AppliedAt)
                .ToListAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var app = await _context.AdmissionApplications.FindAsync(id);
            if (app != null)
            {
                app.Status = status;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var app = await _context.AdmissionApplications.FindAsync(id);
            if (app != null)
            {
                _context.AdmissionApplications.Remove(app);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}