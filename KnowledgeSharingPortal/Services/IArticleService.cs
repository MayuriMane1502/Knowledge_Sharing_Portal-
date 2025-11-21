using KnowledgeSharingPortal.Models.Entities;
using KnowledgeSharingPortal.Models.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KnowledgeSharingPortal.Services
{
    public interface IArticleService
    {
        // Article Approval Methods
        Task<bool> SubmitArticleForApprovalAsync(int articleId, string authorId);
        Task<IEnumerable<PendingArticleViewModel>> GetPendingArticlesAsync();
        Task<bool> ApproveArticleAsync(int articleId, string adminUserId);
        Task<bool> RejectArticleAsync(int articleId, string rejectionReason, string adminUserId);
        Task<IEnumerable<ArticleStatusViewModel>> GetUserArticleStatusesAsync(string userId);
        Task<IEnumerable<ArticleDetailViewModel>> GetApprovedArticlesAsync();

        // Core Article Methods
        Task<IEnumerable<ArticleDetailViewModel>> GetAllArticlesAsync();
        Task<ArticleDetailViewModel> GetArticleByIdAsync(int id, string currentUserId = null);
        Task CreateArticleAsync(ArticleViewModel model, string authorId, List<Microsoft.AspNetCore.Http.IFormFile> attachments = null);
        Task UpdateArticleAsync(ArticleViewModel model, string authorId, List<Microsoft.AspNetCore.Http.IFormFile> attachments = null, List<int> removeAttachmentIds = null, List<int> removeLinkIds = null);
        Task DeleteArticleAsync(int id, string authorId);
        Task<bool> CanUserEditArticleAsync(int articleId, string userId);
        Task<IEnumerable<ArticleDetailViewModel>> SearchArticlesAsync(string searchTerm, string category = null);
        Task<IEnumerable<ArticleDetailViewModel>> GetUserArticlesAsync(string userId);

        // Comment and Like Methods
        Task AddCommentAsync(CommentViewModel model, string userId);
        Task ToggleLikeAsync(int articleId, string userId);

        // Utility Methods
        Task<IEnumerable<string>> GetCategoriesAsync();
        Task SaveAttachmentsAsync(int articleId, List<Microsoft.AspNetCore.Http.IFormFile> files);
        Task RemoveAttachmentsAsync(List<int> attachmentIds);
        Task SaveExternalLinksAsync(int articleId, List<ExternalLinkViewModel> links);
        Task RemoveExternalLinksAsync(List<int> linkIds);
        Task<string> GetAttachmentPathAsync(int attachmentId);

        Task<CommentViewModel> GetCommentByIdAsync(int commentId);
        Task<bool> CanUserEditCommentAsync(int commentId, string userId);
        Task UpdateCommentAsync(CommentViewModel model, string userId);
        Task DeleteCommentAsync(int commentId, string userId);
        Task IncrementViewCountAsync(int id);
    }
}