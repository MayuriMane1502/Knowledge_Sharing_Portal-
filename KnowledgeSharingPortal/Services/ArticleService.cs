using KnowledgeSharingPortal.Data;
using KnowledgeSharingPortal.Data.Repositories;
using KnowledgeSharingPortal.Models.Entities;
using KnowledgeSharingPortal.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace KnowledgeSharingPortal.Services
{
    public class ArticleService : IArticleService
    {
        private readonly IArticleRepository _articleRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepository<Comment> _commentRepository;
        private readonly IRepository<ArticleAttachment> _attachmentRepository;
        private readonly IRepository<ArticleExternalLink> _linkRepository;
        private readonly ApplicationDbContext _context;
        //   private readonly IWebHostEnvironment _environment;
        private readonly Microsoft.AspNetCore.Hosting.IWebHostEnvironment _environment;
        private readonly Microsoft.AspNetCore.Http.IHttpContextAccessor _httpContextAccessor;

        public ArticleService(
              ApplicationDbContext context,
              IArticleRepository articleRepository,
              UserManager<ApplicationUser> userManager,
              IRepository<Comment> commentRepository,
              IRepository<ArticleAttachment> attachmentRepository,
              IRepository<ArticleExternalLink> linkRepository,
              Microsoft.AspNetCore.Hosting.IWebHostEnvironment environment,
              Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        {
            _articleRepository = articleRepository;
            _userManager = userManager;
            _commentRepository = commentRepository;
            _attachmentRepository = attachmentRepository;
            _linkRepository = linkRepository;
            _context = context;
            _environment = environment;
            _httpContextAccessor = httpContextAccessor;
        }

        // Article Approval Methods
        public async Task<bool> SubmitArticleForApprovalAsync(int articleId, string authorId)
        {
            var article = await _articleRepository.GetByIdAsync(articleId);
            if (article == null || article.AuthorId != authorId)
                return false;

            if (article.Status != Article.ArticleStatus.Draft && article.Status != Article.ArticleStatus.Rejected)
                return false;

            article.Status = Article.ArticleStatus.Pending;
            article.SubmittedAt = DateTime.UtcNow;
            article.UpdatedAt = DateTime.UtcNow;

            _articleRepository.Update(article);
            await _articleRepository.SaveAsync();
            return true;
        }

        public async Task<IEnumerable<PendingArticleViewModel>> GetPendingArticlesAsync()
        {
            var articles = await _articleRepository.GetArticlesWithAuthorsForAdminAsync();
            var pendingArticles = articles
                .Where(a => a.Status == Article.ArticleStatus.Pending)
                .OrderBy(a => a.SubmittedAt)
                .ToList();

            return pendingArticles.Select(a => new PendingArticleViewModel
            {
                ArticleId = a.ArticleId,
                Title = a.Title,
                Summary = a.Summary,
                Content = a.Content,
                Category = a.Category,
                AuthorName = $"{a.Author.FirstName} {a.Author.LastName}",
                AuthorId = a.AuthorId,
                SubmittedAt = a.SubmittedAt.Value,
                CreatedAt = a.CreatedAt
            });
        }

        public async Task<bool> ApproveArticleAsync(int articleId, string adminUserId)
        {
            var article = await _articleRepository.GetByIdAsync(articleId);
            if (article == null || article.Status != Article.ArticleStatus.Pending)
                return false;

            article.Status = Article.ArticleStatus.Approved;
            article.ApprovedAt = DateTime.UtcNow;
            article.ApprovedBy = adminUserId;
            article.UpdatedAt = DateTime.UtcNow;

            _articleRepository.Update(article);
            await _articleRepository.SaveAsync();
            return true;
        }

        public async Task<bool> RejectArticleAsync(int articleId, string rejectionReason, string adminUserId)
        {
            var article = await _articleRepository.GetByIdAsync(articleId);
            if (article == null || article.Status != Article.ArticleStatus.Pending)
                return false;

            article.Status = Article.ArticleStatus.Rejected;
            article.RejectionReason = rejectionReason;
            article.RejectedAt = DateTime.UtcNow;
            article.ApprovedBy = adminUserId;
            article.UpdatedAt = DateTime.UtcNow;

            _articleRepository.Update(article);
            await _articleRepository.SaveAsync();
            return true;
        }

        public async Task<IEnumerable<ArticleStatusViewModel>> GetUserArticleStatusesAsync(string userId)
        {
            var articles = await _articleRepository.GetArticlesByUserAsync(userId);

            return articles.Select(a => new ArticleStatusViewModel
            {
                ArticleId = a.ArticleId,
                Title = a.Title,
                Status = a.Status,
                SubmittedAt = a.SubmittedAt ?? a.CreatedAt,
                ApprovedAt = a.ApprovedAt,
                RejectedAt = a.RejectedAt,
                RejectionReason = a.RejectionReason
            }).OrderByDescending(a => a.SubmittedAt);
        }

        public async Task<IEnumerable<ArticleDetailViewModel>> GetApprovedArticlesAsync()
        {
            var articles = await _articleRepository.GetArticlesWithAuthorsAsync();
            return articles.Select(a => MapToArticleDetailViewModel(a, null));
        }

        public async Task<IEnumerable<ArticleDetailViewModel>> GetAllArticlesAsync()
        {
            var articles = await _articleRepository.GetArticlesWithAuthorsAsync();
            var isAdmin = _httpContextAccessor.HttpContext?.User?.IsInRole("Admin") ?? false;

            if (!isAdmin)
            {
                articles = articles.Where(a => a.Status == Article.ArticleStatus.Approved);
            }
            return articles.Select(a => MapToArticleDetailViewModel(a, null));
        }

        public async Task<ArticleDetailViewModel> GetArticleByIdAsync(int id, string currentUserId = null)
        {
            var article = await _articleRepository.GetArticleWithDetailsAsync(id);
            if (article == null) return null;

            if (article.Attachments == null || !article.Attachments.Any())
            {
                var allAttachments = await _attachmentRepository.GetAllAsync();
                article.Attachments = allAttachments.Where(a => a.ArticleId == id).ToList();
            }

            // FIX: Check if external links are loaded
            if (article.ExternalLinks == null || !article.ExternalLinks.Any())
            {
                // Force load external links if not loaded
                var allLinks = await _linkRepository.GetAllAsync();
                article.ExternalLinks = allLinks.Where(l => l.ArticleId == id).ToList();

                // DEBUG: Log external links loading
                Console.WriteLine($"Loaded {article.ExternalLinks.Count} external links for article {id}");
            }
            else
            {
                // DEBUG: Log existing external links
                Console.WriteLine($"Found {article.ExternalLinks.Count} existing external links for article {id}");
            }

            return MapToArticleDetailViewModel(article, currentUserId);
        }

        public async Task IncrementViewCountAsync(int articleId)
        {
            try
            {
                if (_context == null)
                {
                    throw new InvalidOperationException("Database context is not initialized");
                }

                var article = await _context.Articles.FindAsync(articleId);
                if (article != null)
                {
                    article.ViewCount++;
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                // Log the error - you might want to inject ILogger into your service
                Console.WriteLine($"Error incrementing view count: {ex.Message}");
                // Don't throw the exception to prevent breaking the article display
            }
        }


        public async Task CreateArticleAsync(ArticleViewModel model, string authorId, List<Microsoft.AspNetCore.Http.IFormFile> attachments = null)
        {
            var article = new Article
            {
                Title = model.Title,
                Content = model.Content,
                Summary = model.Summary,
                Category = model.Category,
                Tags = model.Tags,
                AuthorId = authorId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Status = Article.ArticleStatus.Draft,
                ApprovedBy = null,
                ApprovedAt = null,
                RejectedAt = null,
                RejectionReason = null,
                SubmittedAt = null
            };

            await _articleRepository.AddAsync(article);
            await _articleRepository.SaveAsync();

            if (attachments != null && attachments.Any(f => f != null && f.Length > 0))
            {
                await SaveAttachmentsAsync(article.ArticleId, attachments.Where(f => f.Length > 0).ToList());
            }

            if (model.ExternalLinks != null && model.ExternalLinks.Any())
            {
                await SaveExternalLinksAsync(article.ArticleId, model.ExternalLinks);
            }
        }

        public async Task UpdateArticleAsync(ArticleViewModel model, string authorId, List<Microsoft.AspNetCore.Http.IFormFile> attachments = null, List<int> removeAttachmentIds = null, List<int> removeLinkIds = null)
        {
            var article = await _articleRepository.GetByIdAsync(model.ArticleId);
            if (article == null || article.AuthorId != authorId)
                throw new UnauthorizedAccessException("You can only edit your own articles");

            article.Title = model.Title;
            article.Content = model.Content;
            article.Summary = model.Summary;
            article.Category = model.Category;
            article.Tags = model.Tags;
            article.UpdatedAt = DateTime.UtcNow;

            _articleRepository.Update(article);
            await _articleRepository.SaveAsync();

            // Handle attachment removals
            if (removeAttachmentIds != null && removeAttachmentIds.Any())
            {
                await RemoveAttachmentsAsync(removeAttachmentIds);
            }

            // Add new attachments
            if (attachments != null && attachments.Any(f => f != null && f.Length > 0))
            {
                await SaveAttachmentsAsync(article.ArticleId, attachments.Where(f => f.Length > 0).ToList());
            }

            // Handle link removals
            if (removeLinkIds != null && removeLinkIds.Any())
            {
                await RemoveExternalLinksAsync(removeLinkIds);
            }

            // Save new external links
            if (model.ExternalLinks != null && model.ExternalLinks.Any())
            {
                await SaveExternalLinksAsync(article.ArticleId, model.ExternalLinks);
            }
        }

        // In ArticleService.cs
        public async Task<CommentViewModel> GetCommentByIdAsync(int commentId)
        {
            var comment = await _context.Comments
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.CommentId == commentId);

            if (comment == null) return null;

            return new CommentViewModel
            {
                CommentId = comment.CommentId,
                ArticleId = comment.ArticleId,
                Content = comment.Content,
                UserName = comment.User.UserName,
                CreatedAt = comment.CreatedAt,
                UserId = comment.UserId
            };
        }

        public async Task<bool> CanUserEditCommentAsync(int commentId, string userId)
        {
            var comment = await _context.Comments
                .FirstOrDefaultAsync(c => c.CommentId == commentId);

            return comment != null && comment.UserId == userId;
        }

        public async Task UpdateCommentAsync(CommentViewModel model, string userId)
        {
            var comment = await _context.Comments
                .FirstOrDefaultAsync(c => c.CommentId == model.CommentId && c.UserId == userId);

            if (comment == null)
                throw new UnauthorizedAccessException("You can only edit your own comments");

            comment.Content = model.Content;
            //comment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteCommentAsync(int commentId, string userId)
        {
            var comment = await _context.Comments
                .FirstOrDefaultAsync(c => c.CommentId == commentId && c.UserId == userId);

            if (comment == null)
                throw new UnauthorizedAccessException("You can only delete your own comments");

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteArticleAsync(int id, string authorId)
        {
            var article = await _articleRepository.GetByIdAsync(id);
            if (article == null || article.AuthorId != authorId)
                throw new UnauthorizedAccessException("You can only delete your own articles");

            // Get all attachments before deleting
            var attachments = await _attachmentRepository.GetAllAsync();
            var articleAttachments = attachments.Where(a => a.ArticleId == id).ToList();

            // Delete physical files
            foreach (var attachment in articleAttachments)
            {
                DeletePhysicalFile(attachment.FilePath);
            }

            _articleRepository.Remove(article);
            await _articleRepository.SaveAsync();
        }

        // ... (other methods remain the same as previous implementation)

        // Utility methods (SaveAttachmentsAsync, RemoveAttachmentsAsync, etc.)
        public async Task SaveAttachmentsAsync(int articleId, List<Microsoft.AspNetCore.Http.IFormFile> files)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "articles");
            Directory.CreateDirectory(uploadsFolder);

            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    // Validate MP4 file size only
                    ValidateMp4FileSize(file);

                    var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var attachment = new ArticleAttachment
                    {
                        ArticleId = articleId,
                        FileName = file.FileName,
                        FilePath = $"/uploads/articles/{uniqueFileName}",
                        FileType = file.ContentType,
                        FileSize = file.Length,
                        UploadedAt = DateTime.UtcNow
                    };

                    await _attachmentRepository.AddAsync(attachment);
                }
            }

            await _attachmentRepository.SaveAsync();
        }

        // MP4 file size validation
        private void ValidateMp4FileSize(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            // Apply size limit only for MP4 files
            if (extension == ".mp4")
            {
                const long maxMp4Size = 50 * 1024 * 1024; // 50MB limit for MP4 only

                if (file.Length > maxMp4Size)
                {
                    throw new InvalidOperationException(
                        $"MP4 file '{file.FileName}' exceeds maximum size limit of 50MB. " +
                        $"Your file size: {file.Length / (1024 * 1024)}MB");
                }
            }
            // No size limits for other file types (PDF, DOC, MP3, etc.)
        }

        public async Task RemoveAttachmentsAsync(List<int> attachmentIds)
        {
            var allAttachments = await _attachmentRepository.GetAllAsync();
            var attachments = allAttachments.Where(a => attachmentIds.Contains(a.AttachmentId)).ToList();

            foreach (var attachment in attachments)
            {
                DeletePhysicalFile(attachment.FilePath);
                _attachmentRepository.Remove(attachment);
            }

            await _attachmentRepository.SaveAsync();
        }

        public async Task SaveExternalLinksAsync(int articleId, List<ExternalLinkViewModel> links)
        {
            foreach (var link in links)
            {
                if (!string.IsNullOrWhiteSpace(link.Url))
                {
                    var externalLink = new ArticleExternalLink
                    {
                        ArticleId = articleId,
                        Url = link.Url,
                        Title = link.Title,
                        Description = link.Description,
                        AddedAt = DateTime.UtcNow
                    };

                    await _linkRepository.AddAsync(externalLink);
                }
            }

            await _linkRepository.SaveAsync();
        }

        public async Task RemoveExternalLinksAsync(List<int> linkIds)
        {
            var allLinks = await _linkRepository.GetAllAsync();
            var links = allLinks.Where(l => linkIds.Contains(l.LinkId)).ToList();

            foreach (var link in links)
            {
                _linkRepository.Remove(link);
            }

            await _linkRepository.SaveAsync();
        }

        public async Task<string> GetAttachmentPathAsync(int attachmentId)
        {
            var attachment = await _attachmentRepository.GetByIdAsync(attachmentId);
            if (attachment == null) return null;

            var filePath = Path.Combine(_environment.WebRootPath, attachment.FilePath.TrimStart('/'));
            return File.Exists(filePath) ? filePath : null;
        }

        public async Task<bool> CanUserEditArticleAsync(int articleId, string userId)
        {
            var article = await _articleRepository.GetByIdAsync(articleId);
            return article != null && article.AuthorId == userId;
        }

        public async Task<IEnumerable<ArticleDetailViewModel>> SearchArticlesAsync(string searchTerm, string category = null)
        {
            var articles = await _articleRepository.SearchArticlesAsync(searchTerm, category);
            var isAdmin = _httpContextAccessor.HttpContext?.User?.IsInRole("Admin") ?? false;

            if (!isAdmin)
            {
                articles = articles.Where(a => a.Status == Article.ArticleStatus.Approved);
            }

            return articles.Select(a => MapToArticleDetailViewModel(a, null));
        }

        public async Task<IEnumerable<ArticleDetailViewModel>> GetUserArticlesAsync(string userId)
        {
            var articles = await _articleRepository.GetArticlesByUserAsync(userId);
            return articles.Select(a => MapToArticleDetailViewModel(a, userId));
        }

        public async Task AddCommentAsync(CommentViewModel model, string userId)
        {
            var comment = new Comment
            {
                Content = model.Content,
                ArticleId = model.ArticleId,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _commentRepository.AddAsync(comment);
            await _commentRepository.SaveAsync();
        }

        public async Task ToggleLikeAsync(int articleId, string userId)
        {
            var isLiked = await _articleRepository.IsArticleLikedByUserAsync(articleId, userId);

            if (isLiked)
            {
                await _articleRepository.RemoveLikeAsync(articleId, userId);
            }
            else
            {
                await _articleRepository.AddLikeAsync(articleId, userId);
            }

            await _articleRepository.SaveAsync();
        }

        public async Task<IEnumerable<string>> GetCategoriesAsync()
        {
            return await _articleRepository.GetCategoriesAsync();
        }

        private void DeletePhysicalFile(string filePath)
        {
            try
            {
                var fullPath = Path.Combine(_environment.WebRootPath, filePath.TrimStart('/'));
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }
            catch (Exception)
            {
                // Log error but don't throw
            }
        }

        private ArticleDetailViewModel MapToArticleDetailViewModel(Article article, string currentUserId)
        {
            if (article == null) return null;

            var viewModel = new ArticleDetailViewModel
            {
                ArticleId = article.ArticleId,
                Title = article.Title ?? string.Empty,
                Content = article.Content,// ?? string.Empty,
                Summary = article.Summary ?? string.Empty,
                Category = article.Category ?? string.Empty,
                Tags = article.Tags ?? string.Empty,
                CreatedAt = article.CreatedAt,
                UpdatedAt = article.UpdatedAt,
                AuthorName = "Unknown Author",
                AuthorId = article.AuthorId ?? string.Empty,
                LikeCount = article.Likes?.Count ?? 0,
                CommentCount = article.Comments?.Count ?? 0,
                ViewCount = article.ViewCount,
                IsLikedByCurrentUser = currentUserId != null &&
                    article.Likes?.Any(l => l.UserId == currentUserId) == true,
                Status = article.Status,
                SubmittedAt = article.SubmittedAt,
                ApprovedAt = article.ApprovedAt,
                RejectedAt = article.RejectedAt,
                RejectionReason = article.RejectionReason,
                Comments = new List<CommentViewModel>(),
                Attachments = new List<AttachmentViewModel>(),
                ExternalLinks = new List<ExternalLinkViewModel>()
            };

            if (article.Author != null)
            {
                viewModel.AuthorName = $"{article.Author.FirstName ?? ""} {article.Author.LastName ?? ""}".Trim();
                if (string.IsNullOrEmpty(viewModel.AuthorName))
                {
                    viewModel.AuthorName = article.Author.Email ?? "Unknown Author";
                }
            }

            if (article.Comments != null)
            {
                viewModel.Comments = article.Comments
                    .Where(c => c != null)
                    .Select(c => new CommentViewModel
                    {
                        CommentId = c.CommentId,
                        Content = c.Content ?? string.Empty,
                        CreatedAt = c.CreatedAt,
                        UserName = GetUserName(c.User),
                        UserId = c.UserId ?? string.Empty,
                        ArticleId = c.ArticleId
                    })
                    .OrderByDescending(c => c.CreatedAt)
                    .ToList();
            }

            if (article.Attachments != null)
            {
                viewModel.Attachments = article.Attachments
                    .Select(a => new AttachmentViewModel
                    {
                        AttachmentId = a.AttachmentId,
                        FileName = a.FileName,
                        FilePath = a.FilePath,
                        FileType = a.FileType,
                        FileSize = a.FileSize,
                        UploadedAt = a.UploadedAt
                    })
                    .OrderBy(a => a.UploadedAt)
                    .ToList();
            }

            if (article.ExternalLinks != null)
            {
                viewModel.ExternalLinks = article.ExternalLinks
                    .Select(l => new ExternalLinkViewModel
                    {
                        LinkId = l.LinkId,
                        Url = l.Url,
                        Title = l.Title,
                        Description = l.Description,
                        AddedAt = l.AddedAt
                    })
                    .OrderBy(l => l.AddedAt)
                    .ToList();
            }

            return viewModel;
        }

        private string GetUserName(ApplicationUser user)
        {
            if (user == null) return "Unknown User";

            var name = $"{user.FirstName ?? ""} {user.LastName ?? ""}".Trim();
            return string.IsNullOrEmpty(name) ? user.Email ?? "Unknown User" : name;
        }
    }
}