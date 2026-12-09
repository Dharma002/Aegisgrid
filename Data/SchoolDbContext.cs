using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StXavier.Models.Entities;

namespace StXavier.Data
{
    public class SchoolDbContext : IdentityDbContext
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options) { }

        public DbSet<SiteSetting> SiteSettings { get; set; }
        public DbSet<HeroSlide> HeroSlides { get; set; }
        public DbSet<SchoolLifeSection> SchoolLifeSections { get; set; }
        public DbSet<GalleryItem> GalleryItems { get; set; }
        public DbSet<AdmissionApplication> AdmissionApplications { get; set; }
        public DbSet<ContactInquiry> ContactInquiries { get; set; }

        public DbSet<AboutPage> AboutPages { get; set; }

        public DbSet<SchoolLifeItem> SchoolLifeItems { get; set; }
    }
}