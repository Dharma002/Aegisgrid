using System.ComponentModel.DataAnnotations;

namespace StXavier.Models.Entities
{
    public class ContactInquiry
    {
        public int Id { get; set; }
        [Required] public string Name { get; set; } = string.Empty;
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Phone] public string? Phone { get; set; }
        [Required] public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}