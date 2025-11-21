using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KnowledgeSharingPortal.Models.Entities
{
    public class ArticleAttachment
    {
        [Key]
        public int AttachmentId { get; set; }

        [Required]
        public int ArticleId { get; set; }

        [Required]
        [StringLength(255)]
        public string FileName { get; set; }

        [Required]
        [StringLength(500)]
        public string FilePath { get; set; }

        [StringLength(100)]
        public string FileType { get; set; }

        public long FileSize { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        [ForeignKey("ArticleId")]
        public virtual Article Article { get; set; }
    }
}