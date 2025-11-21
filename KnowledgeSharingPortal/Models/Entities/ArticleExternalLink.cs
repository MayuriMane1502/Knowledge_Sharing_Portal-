using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KnowledgeSharingPortal.Models.Entities
{
    public class ArticleExternalLink
    {
        [Key]
        public int LinkId { get; set; }

        [Required]
        public int ArticleId { get; set; }

        [Required]
        [StringLength(500)]
        [Column("Url")] // Explicitly map to Url column
        public string Url { get; set; }

        [StringLength(200)]
        public string? Title { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        [ForeignKey("ArticleId")]
        public virtual Article Article { get; set; }
    }
}