using KnowledgeSharingPortal.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KnowledgeSharingPortal.Data.Repositories
{
    public class ArticleRepository : Repository<Article>, IArticleRepository
    {
        private readonly ApplicationDbContext _context;

        public ArticleRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Article>> GetArticlesWithAuthorsAsync()
        {
            return await _context.Articles
                .Include(a => a.Author)
                .Include(a => a.Comments)
                .Include(a => a.Likes)
                .Include(a => a.Attachments)
                .Include(a => a.ExternalLinks)
                .AsSplitQuery()
                .Where(a => a.Status == Article.ArticleStatus.Approved)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Article>> GetArticlesWithAuthorsForAdminAsync()
        {
            return await _context.Articles
                .Include(a => a.Author)
                .Include(a => a.Comments)
                .Include(a => a.Likes)
                .Include(a => a.Attachments)
                .Include(a => a.ExternalLinks)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<Article> GetArticleWithDetailsAsync(int id)
        {
            return await _context.Articles
                .Include(a => a.Author)
                .Include(a => a.Comments)
                    .ThenInclude(c => c.User)
                .Include(a => a.Likes)
                .Include(a => a.Attachments)
                .Include(a => a.ExternalLinks)
                .AsSplitQuery()
                .FirstOrDefaultAsync(a => a.ArticleId == id);
        }

        public async Task<IEnumerable<Article>> SearchArticlesAsync(string searchTerm, string category = null)
        {
            var query = _context.Articles
                .Include(a => a.Author)
                .Include(a => a.Comments)
                .Include(a => a.Likes)
                .Include(a => a.Attachments)
                .Include(a => a.ExternalLinks)
                .AsSplitQuery()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(a =>
                    a.Title.Contains(searchTerm) ||
                    a.Content.Contains(searchTerm) ||
                    a.Tags.Contains(searchTerm) ||
                    a.Summary.Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(a => a.Category == category);
            }

            return await query
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Article>> GetArticlesByUserAsync(string userId)
        {
            return await _context.Articles
                .Include(a => a.Author)
                .Include(a => a.Comments)
                .Include(a => a.Likes)
                .Include(a => a.Attachments)
                .Include(a => a.ExternalLinks)
                .AsSplitQuery()
                .Where(a => a.AuthorId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> IsArticleLikedByUserAsync(int articleId, string userId)
        {
            return await _context.Likes
                .AnyAsync(l => l.ArticleId == articleId && l.UserId == userId);
        }

        public async Task AddLikeAsync(int articleId, string userId)
        {
            var like = new Like
            {
                ArticleId = articleId,
                UserId = userId,
                LikedAt = System.DateTime.UtcNow
            };
            await _context.Likes.AddAsync(like);
        }

        public async Task RemoveLikeAsync(int articleId, string userId)
        {
            var like = await _context.Likes
                .FirstOrDefaultAsync(l => l.ArticleId == articleId && l.UserId == userId);

            if (like != null)
            {
                _context.Likes.Remove(like);
            }
        }

        public async Task<IEnumerable<string>> GetCategoriesAsync()
        {
            return await _context.Articles
                .Where(a => !string.IsNullOrEmpty(a.Category))
                .Select(a => a.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        // Add this method for lightweight edit operations
        public async Task<Article> GetArticleForEditAsync(int id)
        {
            return await _entities
                .Where(a => a.ArticleId == id)
                .Select(a => new Article
                {
                    ArticleId = a.ArticleId,
                    Title = a.Title,
                    Content = a.Content,
                    Summary = a.Summary,
                    Category = a.Category,
                    Tags = a.Tags,
                    AuthorId = a.AuthorId,
                    CreatedAt = a.CreatedAt,
                    UpdatedAt = a.UpdatedAt
                })
                .FirstOrDefaultAsync();
        }
    }
}