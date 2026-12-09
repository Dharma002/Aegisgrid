using System.ComponentModel.DataAnnotations;

namespace StXavier.Models.ViewModels
{
    public class HeroSlideVM
    {
        public int Id { get; set; }
        public int OrderNo { get; set; }
        [Required] public string Title { get; set; } = string.Empty;
        public string? Subtitle { get; set; }
        public IFormFile? BgImageFile { get; set; }
        public IFormFile? CardImageFile { get; set; }
        public string? ExistingBgImage { get; set; }
        public string? ExistingCardImage { get; set; }
        public bool IsActive { get; set; } = true;
    }
}