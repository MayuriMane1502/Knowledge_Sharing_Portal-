using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KnowledgeSharingPortal.Models.Entities
{
    public class Article
    {
        public int ArticleId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        public string? Content { get; set; }

        [Required]
        [StringLength(500)]
        public string Summary { get; set; }

        [Required]
        [StringLength(100)]
        public string Category { get; set; }

        [StringLength(200)]
        public string Tags { get; set; }

        // Author information
        public string AuthorId { get; set; }
        public ApplicationUser Author { get; set; }

        // Approval information
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime? RejectedAt { get; set; }
        public string? RejectionReason { get; set; }

        // Status and timestamps
        public ArticleStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? SubmittedAt { get; set; }

        // Navigation properties
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Like> Likes { get; set; } = new List<Like>();

        public int ViewCount { get; set; } = 0;
        public ICollection<ArticleAttachment> Attachments { get; set; } = new List<ArticleAttachment>();
        public ICollection<ArticleExternalLink> ExternalLinks { get; set; } = new List<ArticleExternalLink>();

        public enum ArticleStatus
        {
            Draft = 0,
            Pending = 1,
            Approved = 2,
            Rejected = 3
        }
    }

    //public class Comment
    //{
    //    public int CommentId { get; set; }
    //    public string Content { get; set; }
    //    public DateTime CreatedAt { get; set; }

    //    public int ArticleId { get; set; }
    //    public Article Article { get; set; }

    //    public string UserId { get; set; }
    //    public ApplicationUser User { get; set; }
    //}

    public class Like
    {
        public int LikeId { get; set; }
        public int ArticleId { get; set; }
        public string UserId { get; set; }
        public DateTime LikedAt { get; set; }

        public Article Article { get; set; }
        public ApplicationUser User { get; set; }
    }

    //public class ArticleAttachment
    //{
    //    public int AttachmentId { get; set; }
    //    public string FileName { get; set; }
    //    public string FilePath { get; set; }
    //    public string FileType { get; set; }
    //    public long FileSize { get; set; }
    //    public DateTime UploadedAt { get; set; }

    //    public int ArticleId { get; set; }
    //    public Article Article { get; set; }
    //}

    //public class ArticleExternalLink
    //{
    //    public int LinkId { get; set; }
    //    public string Url { get; set; }
    //    public string Title { get; set; }
    //    public string Description { get; set; }
    //    public DateTime AddedAt { get; set; }

    //    public int ArticleId { get; set; }
    //    public Article Article { get; set; }
    //}
}