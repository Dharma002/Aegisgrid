using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StXavier.Data;

namespace StXavier.ViewComponents
{
    public class FooterViewComponent : ViewComponent
    {
        private readonly SchoolDbContext _context;
        public FooterViewComponent(SchoolDbContext context) => _context = context;

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var settings = await _context.SiteSettings.FirstOrDefaultAsync();
            return View(settings);
        }
    }
}