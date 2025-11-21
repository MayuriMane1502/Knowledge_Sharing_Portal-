using KnowledgeSharingPortal.Models.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static KnowledgeSharingPortal.Models.Entities.Article;

namespace KnowledgeSharingPortal.Models.ViewModels
{
    public class ArticleViewModel
    {
        public int ArticleId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; }

        //[Required(ErrorMessage = "Content is required")]
        public string? Content { get; set; }

        [StringLength(500, ErrorMessage = "Summary cannot exceed 500 characters")]
        public string Summary { get; set; }

        [Required(ErrorMessage = "Category is required")]
        [StringLength(100, ErrorMessage = "Category cannot exceed 100 characters")]
        public string Category { get; set; }

        [StringLength(200, ErrorMessage = "Tags cannot exceed 200 characters")]
        public string Tags { get; set; }

        // For display only
        public string AuthorName { get; set; }
        public string AuthorId { get; set; }
        public DateTime CreatedAt { get; set; }
        public ArticleStatus Status { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime? RejectedAt { get; set; }
        public string RejectionReason { get; set; }

        // Optional for creation
        public List<AttachmentViewModel> ExistingAttachments { get; set; } = new List<AttachmentViewModel>();
        public List<ExternalLinkViewModel> ExternalLinks { get; set; } = new List<ExternalLinkViewModel>();

        // Only used in Edit mode
        public List<int> RemoveAttachmentIds { get; set; } = new List<int>();
        public List<int> RemoveLinkIds { get; set; } = new List<int>();
    }

    public class ArticleDetailViewModel
    {
        public int ArticleId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Summary { get; set; }
        public string Category { get; set; }
        public string Tags { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string AuthorName { get; set; }
        public string AuthorId { get; set; }
        public int LikeCount { get; set; }
        public int CommentCount { get; set; }
        public int ViewCount { get; set; }
        public bool IsLikedByCurrentUser { get; set; }
        public ArticleStatus Status { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime? RejectedAt { get; set; }
        public string RejectionReason { get; set; }
        public List<CommentViewModel> Comments { get; set; } = new List<CommentViewModel>();
        public List<AttachmentViewModel> Attachments { get; set; } = new List<AttachmentViewModel>();
        public List<ExternalLinkViewModel> ExternalLinks { get; set; } = new List<ExternalLinkViewModel>();
    }

    public class ArticleStatusViewModel
    {
        public int ArticleId { get; set; }
        public string Title { get; set; }
        public ArticleStatus Status { get; set; }
        public DateTime SubmittedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime? RejectedAt { get; set; }
        public string RejectionReason { get; set; }
    }

    //public class PendingArticleViewModel
    //{
    //    public int ArticleId { get; set; }
    //    public string Title { get; set; }
    //    public string Summary { get; set; }
    //    public string Content { get; set; }
    //    public string Category { get; set; }
    //    public string AuthorName { get; set; }
    //    public string AuthorId { get; set; }
    //    public DateTime SubmittedAt { get; set; }
    //    public DateTime CreatedAt { get; set; }
    //}

    public class CommentViewModel
    {
        public int CommentId { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public string UserName { get; set; }
        public string UserId { get; set; }
        public int ArticleId { get; set; }
    }

    public class AttachmentViewModel
    {
        public int AttachmentId { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string FileType { get; set; }
        public long FileSize { get; set; }
        public DateTime UploadedAt { get; set; }
    }

    public class ExternalLinkViewModel
    {
        public int LinkId { get; set; }
        public string Url { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime AddedAt { get; set; }
    }
}