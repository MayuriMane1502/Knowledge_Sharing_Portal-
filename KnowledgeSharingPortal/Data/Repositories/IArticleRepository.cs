using KnowledgeSharingPortal.Models.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KnowledgeSharingPortal.Data.Repositories
{
    public interface IArticleRepository : IRepository<Article>
    {
        Task<IEnumerable<Article>> GetArticlesWithAuthorsAsync();
        Task<IEnumerable<Article>> GetArticlesWithAuthorsForAdminAsync();
        Task<Article> GetArticleWithDetailsAsync(int id);
        Task<IEnumerable<Article>> SearchArticlesAsync(string searchTerm, string category = null);
        Task<IEnumerable<Article>> GetArticlesByUserAsync(string userId);
        Task<bool> IsArticleLikedByUserAsync(int articleId, string userId);
        Task AddLikeAsync(int articleId, string userId);
        Task RemoveLikeAsync(int articleId, string userId);
        Task<IEnumerable<string>> GetCategoriesAsync();
        Task<Article> GetArticleForEditAsync(int id);
    }
}