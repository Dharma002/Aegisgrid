using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StXavier.Data;
using StXavier.Models.Entities;

namespace StXavier.Controllers
{
    public class AboutController : Controller
    {
        private readonly SchoolDbContext _context;

        public AboutController(SchoolDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var about = await _context.AboutPages.FirstOrDefaultAsync() ?? new AboutPage();
            return View(about);
        }
    }
}