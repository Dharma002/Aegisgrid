using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StXavier.Data;

namespace StXavier.Controllers
{
    public class SchoolLifeController : Controller
    {
        private readonly SchoolDbContext _context;

        public SchoolLifeController(SchoolDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? category)
        {
            var query = _context.SchoolLifeItems
                .Where(x => x.IsActive);

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(x => x.Category == category);
            }

            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            ViewBag.SelectedCategory = category;
            return View(items);
        }
    }
}