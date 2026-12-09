using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StXavier.Data;

namespace StXavier.Controllers
{
    public class GalleryController : Controller
    {
        private readonly SchoolDbContext _context;
        public GalleryController(SchoolDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var items = await _context.GalleryItems
                .OrderByDescending(x => x.UploadedAt)
                .ToListAsync();
            return View(items);
        }
    }
}