using KnowledgeSharingPortal.Models.ViewModels;

namespace KnowledgeSharingPortal.Services
{
    public interface IStatsService
    {
        Task<StatsViewModel> GetStatsAsync();
    }
}
