using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StXavier.Data;
using StXavier.Models.Entities;

namespace StXavier.Controllers
{
    public class AdmissionController : Controller
    {
        private readonly SchoolDbContext _context;
        public AdmissionController(SchoolDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            ViewBag.Settings = await _context.SiteSettings.FirstOrDefaultAsync();
            return View();
        }

        [HttpGet]
        public IActionResult Apply() => View();

        [HttpPost]
        public async Task<IActionResult> Apply(AdmissionApplication model)
        {
            if (!ModelState.IsValid) return View(model);

            model.Status = "Pending";
            model.AppliedAt = DateTime.UtcNow;
            _context.AdmissionApplications.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Application submitted successfully! School office will contact you soon.";
            return RedirectToAction(nameof(Apply));
        }
    }
}