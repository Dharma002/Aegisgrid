using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StXavier.Data;
using StXavier.Models.ViewModels;

namespace StXavier.Controllers
{
    public class HomeController : Controller
    {
        private readonly SchoolDbContext _context;
        public HomeController(SchoolDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var vm = new HomeViewModel
            {
                Settings = await _context.SiteSettings.FirstOrDefaultAsync(),
                HeroSlides = await _context.HeroSlides
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.OrderNo)
                    .ToListAsync()
            };
            return View(vm);
        }

        public IActionResult About() => View();
    }
}