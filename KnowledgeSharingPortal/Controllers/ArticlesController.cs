using KnowledgeSharingPortal.Models.Entities;
using KnowledgeSharingPortal.Models.ViewModels;
using KnowledgeSharingPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KnowledgeSharingPortal.Controllers
{
    public class ArticlesController : Controller
    {
        private readonly IArticleService _articleService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<ArticlesController> _logger;

        public ArticlesController(IArticleService articleService, UserManager<ApplicationUser> userManager, ILogger<ArticlesController> logger)
        {
            _articleService = articleService;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: Articles
        public async Task<IActionResult> Index(string searchTerm, string category)
        {
            ViewBag.Categories = await _articleService.GetCategoriesAsync();
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SelectedCategory = category;

            IEnumerable<ArticleDetailViewModel> articles;

            if (!string.IsNullOrEmpty(searchTerm) || !string.IsNullOrEmpty(category))
            {
                articles = await _articleService.SearchArticlesAsync(searchTerm, category);
            }
            else
            {
                articles = await _articleService.GetAllArticlesAsync();
            }

            return View(articles);
        }

        // GET: Articles/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var currentUserId = _userManager.GetUserId(User);
                var article = await _articleService.GetArticleByIdAsync(id, currentUserId);

                if (article == null)
                {
                    return NotFound();
                }

                if (!CanUserViewArticle(article, currentUserId))
                {
                    TempData["ErrorMessage"] = "You don't have permission to view this article.";
                    return RedirectToAction(nameof(Index));
                }

                await _articleService.IncrementViewCountAsync(id);

                return View(article);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving article details for ID {ArticleId}", id);
                TempData["ErrorMessage"] = "An error occurred while loading the article.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Articles/Create
        [HttpGet]
        [Authorize]
        public IActionResult Create()
        {
            return View(new ArticleViewModel());
        }

        // POST: Articles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create(
            ArticleViewModel model,
            List<IFormFile> attachments,
            List<string> linkUrls,
            List<string> linkTitles,
            List<string> linkDescriptions)
        {
            try
            {
                // Remove validation errors for fields that are not used in Create
                ModelState.Remove("ExistingAttachments");
                ModelState.Remove("ExternalLinks");
                ModelState.Remove("RemoveAttachmentIds");
                ModelState.Remove("RemoveLinkIds");
                ModelState.Remove("AuthorId");
                ModelState.Remove("AuthorName");
                ModelState.Remove("RejectionReason");

                if (ModelState.IsValid)
                {
                    // Build external links from form data
                    if (linkUrls != null && linkUrls.Any(u => !string.IsNullOrWhiteSpace(u)))
                    {
                        model.ExternalLinks = new List<ExternalLinkViewModel>();
                        for (int i = 0; i < linkUrls.Count; i++)
                        {
                            if (!string.IsNullOrWhiteSpace(linkUrls[i]))
                            {
                                model.ExternalLinks.Add(new ExternalLinkViewModel
                                {
                                    Url = linkUrls[i],
                                    Title = linkTitles != null && i < linkTitles.Count ? linkTitles[i] : null,
                                    Description = linkDescriptions != null && i < linkDescriptions.Count ? linkDescriptions[i] : null
                                });
                            }
                        }
                        _logger.LogInformation($"Created {model.ExternalLinks.Count} external links");
                    }

                    var userId = _userManager.GetUserId(User);
                    await _articleService.CreateArticleAsync(model, userId, attachments);

                    TempData["SuccessMessage"] = "Article created successfully as draft! You can submit it for approval when ready.";
                    return RedirectToAction(nameof(MyArticles));
                }
                else
                {
                    TempData["ErrorMessage"] = "Please correct the validation errors.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating article");
                TempData["ErrorMessage"] = $"An error occurred while creating the article: {ex.Message}";
            }

            return View(model);
        }
        // GET: Articles/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = _userManager.GetUserId(User);
            var canEdit = await _articleService.CanUserEditArticleAsync(id, userId);

            if (!canEdit)
            {
                TempData["ErrorMessage"] = "You can only edit your own articles.";
                return RedirectToAction(nameof(MyArticles));
            }

            var article = await _articleService.GetArticleByIdAsync(id, userId);
            if (article == null)
            {
                return NotFound();
            }

            // Don't allow editing of approved articles
            if (article.Status == Article.ArticleStatus.Approved)
            {
                TempData["ErrorMessage"] = "Approved articles cannot be edited. Please contact an administrator.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var model = new ArticleViewModel
            {
                ArticleId = article.ArticleId,
                Title = article.Title,
                Content = article.Content,
                Summary = article.Summary,
                Category = article.Category,
                Tags = article.Tags,
                ExistingAttachments = article.Attachments,
                ExternalLinks = article.ExternalLinks
            };

            return View(model);
        }

        // POST: Articles/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id, ArticleViewModel model, List<IFormFile> attachments,
            List<int> removeAttachmentIds, List<string> linkUrls, List<string> linkTitles,
            List<string> linkDescriptions, List<int> removeLinkIds)
        {
            if (id != model.ArticleId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                try
                {
                    // Build new external links
                    if (linkUrls != null && linkUrls.Any())
                    {
                        model.ExternalLinks = new List<ExternalLinkViewModel>();
                        for (int i = 0; i < linkUrls.Count; i++)
                        {
                            if (!string.IsNullOrWhiteSpace(linkUrls[i]))
                            {
                                model.ExternalLinks.Add(new ExternalLinkViewModel
                                {
                                    Url = linkUrls[i],
                                    Title = linkTitles != null && i < linkTitles.Count ? linkTitles[i] : null,
                                    Description = linkDescriptions != null && i < linkDescriptions.Count ? linkDescriptions[i] : null
                                });
                            }
                        }
                    }

                    var userId = _userManager.GetUserId(User);
                    await _articleService.UpdateArticleAsync(model, userId, attachments, removeAttachmentIds, removeLinkIds);

                    TempData["SuccessMessage"] = "Article updated successfully!";
                    return RedirectToAction(nameof(Details), new { id = model.ArticleId });
                }
                catch (UnauthorizedAccessException)
                {
                    TempData["ErrorMessage"] = "You can only edit your own articles.";
                    return RedirectToAction(nameof(MyArticles));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating article");
                    TempData["ErrorMessage"] = "An error occurred while updating the article: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please correct the validation errors.";
            }

            // Reload existing data if validation fails
            //var article = await _articleService.GetArticleByIdAsync(id, _userManager.GetUserId(User));
            //model.ExistingAttachments = article?.Attachments;
            //model.ExternalLinks = article?.ExternalLinks;

            try
            {
                var currentUserId = _userManager.GetUserId(User);
                var article = await _articleService.GetArticleByIdAsync(id, currentUserId);

                if (article != null)
                {
                    model.ExistingAttachments = article.Attachments;
                    model.ExternalLinks = article.ExternalLinks;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to load article data for view");
                // Continue with existing model
            }

            return View(model);
        }

        // POST: Articles/SubmitForApproval/5
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitForApproval(int id)
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var result = await _articleService.SubmitArticleForApprovalAsync(id, userId);

                if (result)
                {
                    TempData["SuccessMessage"] = "Article submitted for approval successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to submit article for approval. Article may not be in draft status or you don't have permission.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting article for approval");
                TempData["ErrorMessage"] = "An error occurred while submitting the article for approval.";
            }

            return RedirectToAction(nameof(MyArticles));
        }

        // GET: Articles/MyArticleStatus
        [Authorize]
        public async Task<IActionResult> MyArticleStatus()
        {
            var userId = _userManager.GetUserId(User);
            var statuses = await _articleService.GetUserArticleStatusesAsync(userId);
            return View(statuses);
        }

        // GET: Articles/MyArticles
        [Authorize]
        public async Task<IActionResult> MyArticles()
        {
            var userId = _userManager.GetUserId(User);
            var articles = await _articleService.GetUserArticlesAsync(userId);
            return View(articles);
        }

        // GET: Articles/Pending (Admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Pending()
        {
            var pendingArticles = await _articleService.GetPendingArticlesAsync();
            return View(pendingArticles);
        }

        // POST: Articles/Approve/5 (Admin only)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            try
            {
                var adminUserId = _userManager.GetUserId(User);
                var result = await _articleService.ApproveArticleAsync(id, adminUserId);

                if (result)
                {
                    TempData["SuccessMessage"] = "Article approved successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to approve article. Article may not be in pending status.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving article {ArticleId}", id);
                TempData["ErrorMessage"] = "An error occurred while approving the article.";
            }

            return RedirectToAction(nameof(Pending));
        }

        // POST: Articles/Reject/5 (Admin only)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string rejectionReason)
        {
            try
            {
                var adminUserId = _userManager.GetUserId(User);
                var result = await _articleService.RejectArticleAsync(id, rejectionReason, adminUserId);

                if (result)
                {
                    TempData["SuccessMessage"] = "Article rejected successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to reject article. Article may not be in pending status.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rejecting article {ArticleId}", id);
                TempData["ErrorMessage"] = "An error occurred while rejecting the article.";
            }

            return RedirectToAction(nameof(Pending));
        }

        // POST: Articles/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                await _articleService.DeleteArticleAsync(id, userId);
                TempData["SuccessMessage"] = "Article deleted successfully!";
                return RedirectToAction(nameof(MyArticles));
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // POST: Articles/Like/5
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Like(int id)
        {
            var userId = _userManager.GetUserId(User);
            await _articleService.ToggleLikeAsync(id, userId);
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Articles/EditComment/5
        [Authorize]
        public async Task<IActionResult> EditComment(int id)
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var canEdit = await _articleService.CanUserEditCommentAsync(id, userId);

                if (!canEdit)
                {
                    TempData["ErrorMessage"] = "You can only edit your own comments.";
                    return RedirectToAction(nameof(Details), new { id = await GetArticleIdFromComment(id) });
                }

                var comment = await _articleService.GetCommentByIdAsync(id);
                if (comment == null)
                {
                    return NotFound();
                }

                return View(comment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading comment for edit");
                TempData["ErrorMessage"] = "Error loading comment.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Articles/EditComment/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> EditComment(int id, CommentViewModel model)
        {
            if (id != model.CommentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var userId = _userManager.GetUserId(User);
                    await _articleService.UpdateCommentAsync(model, userId);

                    TempData["SuccessMessage"] = "Comment updated successfully!";
                    return RedirectToAction(nameof(Details), new { id = model.ArticleId });
                }
                catch (UnauthorizedAccessException)
                {
                    TempData["ErrorMessage"] = "You can only edit your own comments.";
                    return RedirectToAction(nameof(Details), new { id = model.ArticleId });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating comment");
                    TempData["ErrorMessage"] = "Error updating comment.";
                }
            }

            return View(model);
        }

        // POST: Articles/DeleteComment/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteComment(int id)
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var comment = await _articleService.GetCommentByIdAsync(id);

                await _articleService.DeleteCommentAsync(id, userId);

                TempData["SuccessMessage"] = "Comment deleted successfully!";
                return RedirectToAction(nameof(Details), new { id = comment.ArticleId });
            }
            catch (UnauthorizedAccessException)
            {
                TempData["ErrorMessage"] = "You can only delete your own comments.";
                return RedirectToAction(nameof(Details), new { id = await GetArticleIdFromComment(id) });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting comment");
                TempData["ErrorMessage"] = "Error deleting comment.";
                return RedirectToAction(nameof(Details), new { id = await GetArticleIdFromComment(id) });
            }
        }

        private async Task<int> GetArticleIdFromComment(int commentId)
        {
            var comment = await _articleService.GetCommentByIdAsync(commentId);
            return comment?.ArticleId ?? 0;
        }

        // POST: Articles/AddComment
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> AddComment(int articleId, string commentText)
        {
            if (string.IsNullOrWhiteSpace(commentText))
            {
                TempData["ErrorMessage"] = "Comment cannot be empty.";
                return RedirectToAction(nameof(Details), new { id = articleId });
            }

            try
            {
                // Check if article exists and is approved
                var article = await _articleService.GetArticleByIdAsync(articleId);
                if (article == null)
                {
                    TempData["ErrorMessage"] = "Article not found.";
                    return RedirectToAction(nameof(Index));
                }

                if (article.Status != Article.ArticleStatus.Approved)
                {
                    TempData["ErrorMessage"] = "You can only comment on approved articles.";
                    return RedirectToAction(nameof(Details), new { id = articleId });
                }

                var userId = _userManager.GetUserId(User);

                var commentModel = new CommentViewModel
                {
                    ArticleId = articleId,
                    Content = commentText
                };

                await _articleService.AddCommentAsync(commentModel, userId);
                TempData["SuccessMessage"] = "Comment posted successfully!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error posting comment");
                TempData["ErrorMessage"] = "Error posting comment. Please try again.";
            }

            return RedirectToAction(nameof(Details), new { id = articleId });
        }

        // GET: Download Attachment
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> DownloadAttachment(int id)
        {
            try
            {
                var filePath = await _articleService.GetAttachmentPathAsync(id);
                if (string.IsNullOrEmpty(filePath))
                {
                    TempData["ErrorMessage"] = "File not found.";
                    return NotFound();
                }

                var memory = new MemoryStream();
                using (var stream = new FileStream(filePath, FileMode.Open))
                {
                    await stream.CopyToAsync(memory);
                }
                memory.Position = 0;

                var fileName = Path.GetFileName(filePath);
                var contentType = GetContentType(filePath);

                return File(memory, contentType, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading attachment {AttachmentId}", id);
                TempData["ErrorMessage"] = "Error downloading file.";
                return NotFound();
            }
        }

        private bool CanUserViewArticle(ArticleDetailViewModel article, string currentUserId)
        {
            // Admins can view all articles
            if (User.IsInRole("Admin"))
                return true;

            // Authors can view their own articles regardless of status
            if (article.AuthorId == currentUserId)
                return true;

            // Regular users can only view approved articles
            return article.Status == Article.ArticleStatus.Approved;
        }

        private string GetContentType(string path)
        {
            var types = new Dictionary<string, string>
            {
                {".pdf", "application/pdf"},
                {".doc", "application/msword"},
                {".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document"},
                {".xls", "application/vnd.ms-excel"},
                {".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"},
                {".ppt", "application/vnd.ms-powerpoint"},
                {".pptx", "application/vnd.openxmlformats-officedocument.presentationml.presentation"},
                {".png", "image/png"},
                {".jpg", "image/jpeg"},
                {".jpeg", "image/jpeg"},
                {".gif", "image/gif"},
                {".zip", "application/zip"},
                {".txt", "text/plain"}
            };

            var ext = Path.GetExtension(path).ToLowerInvariant();
            return types.ContainsKey(ext) ? types[ext] : "application/octet-stream";
        }
    }
}