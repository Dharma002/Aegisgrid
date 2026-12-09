using System.ComponentModel.DataAnnotations;

namespace StXavier.Models.Entities
{
    public class SchoolLifeSection
    {
        public int Id { get; set; }
        [Required] public string Title { get; set; } = string.Empty;
        [Required] public string Description { get; set; } = string.Empty;
        public string? Category { get; set; }
        public string? ImagePath { get; set; }
    }
}