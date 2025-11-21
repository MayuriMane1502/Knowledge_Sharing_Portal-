// Models/Entities/OtpVerification.cs
using System.ComponentModel.DataAnnotations;

namespace KnowledgeSharingPortal.Models.Entities
{
    public class OtpVerification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(6)]
        public string Otp { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }

        public bool IsUsed { get; set; }
        public DateTime? UsedAt { get; set; }
    }
}