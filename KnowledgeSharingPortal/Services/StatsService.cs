using KnowledgeSharingPortal.Data;
using KnowledgeSharingPortal.Models; // Adjust based on your project namespace
using KnowledgeSharingPortal.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace KnowledgeSharingPortal.Services
{
    public class StatsService : IStatsService
    {
        private readonly ApplicationDbContext _context;

        public StatsService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<StatsViewModel> GetStatsAsync()
        {
            var stats = new StatsViewModel
            {
                TotalUsers = await _context.Users.CountAsync(),
                TotalArticles = await _context.Articles.CountAsync()
            };

            return stats;
        }
    }
}