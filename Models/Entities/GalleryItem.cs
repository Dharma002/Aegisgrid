using System.ComponentModel.DataAnnotations;

namespace StXavier.Models.Entities
{
    public class GalleryItem
    {
        public int Id { get; set; }
        [Required] public string Title { get; set; } = string.Empty;
        public string? Category { get; set; }
        [Required] public string ImagePath { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}