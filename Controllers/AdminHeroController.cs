using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StXavier.Data;
using StXavier.Models.Entities;
using StXavier.Models.ViewModels;
using StXavier.Services;

namespace StXavier.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminHeroController : Controller
    {
        private readonly SchoolDbContext _context;
        private readonly IFileService _fileService;

        public AdminHeroController(SchoolDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task<IActionResult> Index()
        {
            var slides = await _context.HeroSlides.OrderBy(x => x.OrderNo).ToListAsync();
            return View(slides);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(HeroSlideVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var bgPath = await _fileService.SaveFileAsync(vm.BgImageFile, "slides");
            var cardPath = vm.CardImageFile != null
                ? await _fileService.SaveFileAsync(vm.CardImageFile, "slides")
                : bgPath;

            var slide = new HeroSlide
            {
                OrderNo = vm.OrderNo,
                Title = vm.Title,
                Subtitle = vm.Subtitle,
                BgImagePath = bgPath,
                CardImagePath = cardPath,
                IsActive = vm.IsActive
            };

            _context.HeroSlides.Add(slide);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var slide = await _context.HeroSlides.FindAsync(id);
            if (slide == null) return NotFound();
            return View(slide);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HeroSlide model, IFormFile? bgImage, IFormFile? cardImage)
        {
            if (id != model.Id) return NotFound();
            if (!ModelState.IsValid) return View(model);

            var existing = await _context.HeroSlides.FindAsync(id);
            if (existing == null) return NotFound();

            existing.OrderNo = model.OrderNo;
            existing.Title = model.Title;
            existing.Subtitle = model.Subtitle;
            existing.IsActive = model.IsActive;

            var sameImage = existing.BgImagePath == existing.CardImagePath;

            if (bgImage != null)
            {
                if (!sameImage || cardImage != null)
                {
                    _fileService.DeleteFile(existing.BgImagePath);
                }

                var newBgPath = await _fileService.SaveFileAsync(bgImage, "slides");
                existing.BgImagePath = newBgPath;

                if (sameImage && cardImage == null)
                {
                    existing.CardImagePath = newBgPath;
                }
            }

            if (cardImage != null)
            {
                if (!sameImage)
                {
                    _fileService.DeleteFile(existing.CardImagePath);
                }
                existing.CardImagePath = await _fileService.SaveFileAsync(cardImage, "slides");
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Hero slide updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var slide = await _context.HeroSlides.FindAsync(id);
            if (slide != null)
            {
                _fileService.DeleteFile(slide.BgImagePath);
                if (slide.CardImagePath != slide.BgImagePath)
                {
                    _fileService.DeleteFile(slide.CardImagePath);
                }
                _context.HeroSlides.Remove(slide);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}