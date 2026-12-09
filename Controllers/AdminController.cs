using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StXavier.Data;
using StXavier.Models.Entities;
using StXavier.Services;

namespace StXavier.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly SchoolDbContext _context;
        private readonly IFileService _fileService;

        public AdminController(SchoolDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.SlidesCount = await _context.HeroSlides.CountAsync();
            ViewBag.AdmissionsCount = await _context.AdmissionApplications.CountAsync();
            ViewBag.GalleryCount = await _context.GalleryItems.CountAsync();
            ViewBag.InquiriesCount = await _context.ContactInquiries.CountAsync();
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Settings()
        {
            var settings = await _context.SiteSettings.FirstOrDefaultAsync() ?? new SiteSetting();
            return View(settings);
        }

        [HttpPost]
        public async Task<IActionResult> Settings(SiteSetting model, IFormFile? logoFile)
        {
            var settings = await _context.SiteSettings.FirstOrDefaultAsync();
            if (settings == null)
            {
                settings = new SiteSetting();
                _context.SiteSettings.Add(settings);
            }

            settings.SchoolName = model.SchoolName;
            settings.SessionYear = model.SessionYear;
            settings.Phone = model.Phone;
            settings.Email = model.Email;
            settings.Address = model.Address;

            if (logoFile != null)
            {
                _fileService.DeleteFile(settings.LogoPath);
                settings.LogoPath = await _fileService.SaveFileAsync(logoFile, "logo");
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Settings updated successfully!";
            return RedirectToAction(nameof(Settings));
        }
    }
}