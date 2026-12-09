using System.ComponentModel.DataAnnotations;

namespace StXavier.Models.Entities
{
    public class SiteSetting
    {
        public int Id { get; set; }
        [Required] public string SchoolName { get; set; } = "St. Xavier's School";
        public string? LogoPath { get; set; }
        public string? SessionYear { get; set; } = "2027-28";
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
    }
}