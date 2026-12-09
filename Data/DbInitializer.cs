using Microsoft.AspNetCore.Identity;
using StXavier.Models.Entities;

namespace StXavier.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<SchoolDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await context.Database.EnsureCreatedAsync();

            // 1. Admin Role & Default Admin User
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            var adminEmail = "admin@stxaviers.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                await userManager.CreateAsync(admin, "Admin@123");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            // 2. Default School Settings
            if (!context.SiteSettings.Any())
            {
                context.SiteSettings.Add(new SiteSetting
                {
                    SchoolName = "St. Xavier's School",
                    LogoPath = "/uploads/logo/logo.png",
                    SessionYear = "2027-28",
                    Phone = "9523998198",
                    Email = "stxaviertapu@gmail.com",
                    Address = "Tappu, Bahadurganj, Dist: Kishanganj, Bihar - 855101"
                });
            }

            // 3. Default 4 Hero Slides (Exact Screenshot Data)
            if (!context.HeroSlides.Any())
            {
                context.HeroSlides.AddRange(
                    new HeroSlide { OrderNo = 1, Title = "Welcome to St. Xavier School", Subtitle = "Nurturing young minds through academic excellence, strong moral values, and holistic development in a safe, inspiring campus environment.", BgImagePath = "/uploads/slides/slide1.jpg", CardImagePath = "/uploads/slides/slide1.jpg", IsActive = true },
                    new HeroSlide { OrderNo = 2, Title = "Future-Ready STEM & Digital Learning", Subtitle = "Modern computer labs, smart classrooms, and hands-on science experiments to prepare students for tomorrow.", BgImagePath = "/uploads/slides/slide2.jpg", CardImagePath = "/uploads/slides/slide2.jpg", IsActive = true },
                    new HeroSlide { OrderNo = 3, Title = "Beyond Books: Music, Art & Culture", Subtitle = "Encouraging creativity, confidence, and teamwork through music, dance, fine arts, and cultural celebrations.", BgImagePath = "/uploads/slides/slide3.jpg", CardImagePath = "/uploads/slides/slide3.jpg", IsActive = true },
                    new HeroSlide { OrderNo = 4, Title = "World-Class Campus Facilities", Subtitle = "Spacious playgrounds, library, safe transport, and a green, student-friendly learning environment.", BgImagePath = "/uploads/slides/slide4.jpg", CardImagePath = "/uploads/slides/slide4.jpg", IsActive = true }
                );
            }

            await context.SaveChangesAsync();
        }
    }
}