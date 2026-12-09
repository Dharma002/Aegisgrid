using System.ComponentModel.DataAnnotations;

namespace StXavier.Models.Entities
{
    public class AdmissionApplication
    {
        public int Id { get; set; }
        [Required] public string StudentName { get; set; } = string.Empty;
        [Required] public string ClassApplied { get; set; } = string.Empty;
        [Required] public string ParentName { get; set; } = string.Empty;
        [Required, Phone] public string Phone { get; set; } = string.Empty;
        [EmailAddress] public string? Email { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    }
}