using System.ComponentModel.DataAnnotations;

namespace StXavier.Models.Entities
{
    public class AboutPage
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = "About St. Xavier's School";

        public string? Subtitle { get; set; } = "Nurturing Excellence Since Establishment";

        [Required]
        public string Description { get; set; } = "Write about your school history and values here.";

        public string? Vision { get; set; }
        public string? Mission { get; set; }

        public string? PrincipalName { get; set; }
        public string? PrincipalMessage { get; set; }

        public string? CampusImagePath { get; set; }
        public string? PrincipalImagePath { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}