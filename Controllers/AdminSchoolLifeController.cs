using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StXavier.Data;
using StXavier.Models.Entities;
using StXavier.Services;

namespace StXavier.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminSchoolLifeController : Controller
    {
        private readonly SchoolDbContext _context;
        private readonly IFileService _fileService;

        public AdminSchoolLifeController(SchoolDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _context.SchoolLifeItems
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
            return View(items);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new SchoolLifeItem());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SchoolLifeItem model, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (imageFile != null)
            {
                model.ImagePath = await _fileService.SaveFileAsync(imageFile, "school-life");
            }

            model.CreatedAt = DateTime.UtcNow;
            _context.SchoolLifeItems.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "School Life activity added successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.SchoolLifeItems.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SchoolLifeItem model, IFormFile? imageFile)
        {
            if (id != model.Id) return NotFound();
            if (!ModelState.IsValid) return View(model);

            var existing = await _context.SchoolLifeItems.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Title = model.Title;
            existing.Category = model.Category;
            existing.Description = model.Description;
            existing.IsActive = model.IsActive;

            if (imageFile != null)
            {
                _fileService.DeleteFile(existing.ImagePath);
                existing.ImagePath = await _fileService.SaveFileAsync(imageFile, "school-life");
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "School Life activity updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.SchoolLifeItems.FindAsync(id);
            if (item != null)
            {
                _fileService.DeleteFile(item.ImagePath);
                _context.SchoolLifeItems.Remove(item);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Item deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}