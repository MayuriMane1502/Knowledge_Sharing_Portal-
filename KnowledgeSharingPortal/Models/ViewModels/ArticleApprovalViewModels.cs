using KnowledgeSharingPortal.Models.Entities;
using System.ComponentModel.DataAnnotations;
using static KnowledgeSharingPortal.Models.Entities.Article;

namespace KnowledgeSharingPortal.Models.ViewModels
{
    public class PendingArticleViewModel
    {
        public int ArticleId { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }
        public string Content { get; set; }
        public string Category { get; set; }
        public string AuthorName { get; set; }
        public string AuthorId { get; set; }
        public DateTime SubmittedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    //public class ArticleApprovalViewModel
    //{
    //    public int ArticleId { get; set; }

    //    [Required]
    //    [Display(Name = "Decision")]
    //    public ApprovalDecision Decision { get; set; }

    //    [Display(Name = "Rejection Reason")]
    //    [StringLength(500)]
    //    public string? RejectionReason { get; set; }
    //}

    //public enum ApprovalDecision
    //{
    //    Approve,
    //    Reject
    //}
    public class ArticleApprovalViewModel
    {
        public int ArticleId { get; set; }
        public ApprovalDecision Decision { get; set; }
        public string RejectionReason { get; set; }
    }

    public enum ApprovalDecision
    {
        Approve,
        Reject
    }

    //public class ArticleStatusViewModel
    //{
    //    public int ArticleId { get; set; }
    //    public string Title { get; set; }
    //    public ArticleStatusViewModel Status { get; set; }
    //    public DateTime SubmittedAt { get; set; }
    //    public DateTime? ApprovedAt { get; set; }
    //    public DateTime? RejectedAt { get; set; }
    //    public string? RejectionReason { get; set; }
    //    public string StatusDisplay => Status.ToString();
    //}

    //public class ArticleStatusViewModel
    //{
    //    public int ArticleId { get; set; }
    //    public string Title { get; set; }
    //    public ArticleStatus Status { get; set; } = ArticleStatus.Draft; // Make sure this matches the enum type
    //    public DateTime SubmittedAt { get; set; }
    //    public DateTime? ApprovedAt { get; set; }
    //    public DateTime? RejectedAt { get; set; }
    //    public string RejectionReason { get; set; }
    //    public string StatusDisplay => Status.ToString();
    //}
}