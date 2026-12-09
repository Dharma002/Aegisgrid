using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StXavier.Data;
using StXavier.Models.Entities;
using StXavier.Services;

namespace StXavier.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminAboutController : Controller
    {
        private readonly SchoolDbContext _context;
        private readonly IFileService _fileService;

        public AdminAboutController(SchoolDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var about = await _context.AboutPages.FirstOrDefaultAsync();
            if (about == null)
            {
                about = new AboutPage();
                _context.AboutPages.Add(about);
                await _context.SaveChangesAsync();
            }
            return View(about);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(AboutPage model, IFormFile? campusImage, IFormFile? principalImage)
        {
            if (!ModelState.IsValid)
                return View(model);

            var existing = await _context.AboutPages.FirstOrDefaultAsync();
            if (existing == null)
            {
                existing = new AboutPage();
                _context.AboutPages.Add(existing);
            }

            existing.Title = model.Title;
            existing.Subtitle = model.Subtitle;
            existing.Description = model.Description;
            existing.Vision = model.Vision;
            existing.Mission = model.Mission;
            existing.PrincipalName = model.PrincipalName;
            existing.PrincipalMessage = model.PrincipalMessage;
            existing.UpdatedAt = DateTime.UtcNow;

            if (campusImage != null)
            {
                _fileService.DeleteFile(existing.CampusImagePath);
                existing.CampusImagePath = await _fileService.SaveFileAsync(campusImage, "about");
            }

            if (principalImage != null)
            {
                _fileService.DeleteFile(existing.PrincipalImagePath);
                existing.PrincipalImagePath = await _fileService.SaveFileAsync(principalImage, "about");
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "About page updated successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}