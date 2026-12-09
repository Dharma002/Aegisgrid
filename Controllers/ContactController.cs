using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StXavier.Data;
using StXavier.Models.Entities;

namespace StXavier.Controllers
{
    public class ContactController : Controller
    {
        private readonly SchoolDbContext _context;
        public ContactController(SchoolDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.Settings = await _context.SiteSettings.FirstOrDefaultAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(ContactInquiry model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Settings = await _context.SiteSettings.FirstOrDefaultAsync();
                return View(model);
            }

            _context.ContactInquiries.Add(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Message sent! We will get back to you soon.";
            return RedirectToAction(nameof(Index));
        }
    }
}