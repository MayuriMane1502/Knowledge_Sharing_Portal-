using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using KnowledgeSharingPortal.Services;
using KnowledgeSharingPortal.Models.ViewModels;

namespace KnowledgeSharingPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ArticleApprovalController : Controller
    {
        private readonly IArticleService _articleService;
        private readonly ILogger<ArticleApprovalController> _logger;

        public ArticleApprovalController(IArticleService articleService, ILogger<ArticleApprovalController> logger)
        {
            _articleService = articleService;
            _logger = logger;
        }



        // GET: ArticleApproval/Pending
        public async Task<IActionResult> Pending()
        {
            var pendingArticles = await _articleService.GetPendingArticlesAsync();
            return View(pendingArticles);
        }

        // GET: ArticleApproval/Review/5
        public async Task<IActionResult> Review(int id)
        {
            var article = await _articleService.GetArticleByIdAsync(id);
            if (article == null)
            {
                return NotFound();
            }

            return View(article);
        }



        // POST: ArticleApproval/Approve
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(ArticleApprovalViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var adminUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                    if (model.Decision == ApprovalDecision.Approve)
                    {
                        var result = await _articleService.ApproveArticleAsync(model.ArticleId, adminUserId);
                        if (result)
                        {
                            TempData["SuccessMessage"] = "Article approved successfully!";
                        }
                        else
                        {
                            TempData["ErrorMessage"] = "Failed to approve article.";
                        }
                    }
                    else
                    {
                        var result = await _articleService.RejectArticleAsync(model.ArticleId, model.RejectionReason, adminUserId);
                        if (result)
                        {
                            TempData["SuccessMessage"] = "Article rejected successfully.";
                        }
                        else
                        {
                            TempData["ErrorMessage"] = "Failed to reject article.";
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing article approval for article ID {ArticleId}", model.ArticleId);
                    TempData["ErrorMessage"] = "An error occurred while processing your request.";
                }
            }

            return RedirectToAction(nameof(Pending));
        }

        // GET: ArticleApproval/Stats
        public async Task<IActionResult> Stats()
        {
            // You can add statistics here later
            return View();
        }
    }
}