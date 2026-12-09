using System.ComponentModel.DataAnnotations;

namespace StXavier.Models.Entities
{
    public class HeroSlide
    {
        public int Id { get; set; }
        public int OrderNo { get; set; }
        [Required] public string Title { get; set; } = string.Empty;
        public string? Subtitle { get; set; }
        public string? BgImagePath { get; set; }
        public string? CardImagePath { get; set; }
        public bool IsActive { get; set; } = true;
    }
}