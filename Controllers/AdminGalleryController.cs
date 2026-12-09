using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StXavier.Data;
using StXavier.Models.Entities;
using StXavier.Services;

namespace StXavier.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminGalleryController : Controller
    {
        private readonly SchoolDbContext _context;
        private readonly IFileService _fileService;

        public AdminGalleryController(SchoolDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _context.GalleryItems.OrderByDescending(x => x.UploadedAt).ToListAsync();
            return View(items);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(string title, string category, IFormFile imageFile)
        {
            if (imageFile == null) return View();

            var path = await _fileService.SaveFileAsync(imageFile, "gallery");
            _context.GalleryItems.Add(new GalleryItem
            {
                Title = title,
                Category = category,
                ImagePath = path!
            });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.GalleryItems.FindAsync(id);
            if (item != null)
            {
                _fileService.DeleteFile(item.ImagePath);
                _context.GalleryItems.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}