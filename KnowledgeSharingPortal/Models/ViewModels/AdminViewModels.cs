using System.ComponentModel.DataAnnotations;

namespace KnowledgeSharingPortal.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalArticles { get; set; }
        // Removed: TotalComments and TotalLikes
        public List<UserViewModel> RecentUsers { get; set; } = new List<UserViewModel>();
        public ChartDataViewModel ChartData { get; set; } = new ChartDataViewModel();
    }

    public class UserViewModel
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }       
        public bool EmailConfirmed { get; set; }
        public IList<string> Roles { get; set; } = new List<string>();
    }

    public class UserDetailViewModel
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public bool EmailConfirmed { get; set; }
        public IList<string> Roles { get; set; } = new List<string>();
        public int ArticlesCount { get; set; }
        public int CommentsCount { get; set; }
        public int LikesCount { get; set; }
        public DateTimeOffset? LastLogin { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }

    public class EditUserViewModel
    {
        public string Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(100)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public bool IsActive { get; set; }
        public IList<string> SelectedRoles { get; set; } = new List<string>();
        public IList<string> AvailableRoles { get; set; } = new List<string>();
    }

    public class UserAnalyticsViewModel
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int UsersWithArticles { get; set; }
        public int ReadersOnly { get; set; }
        public IList<UserContributionViewModel> TopContributors { get; set; } = new List<UserContributionViewModel>();
        public IList<ActivityViewModel> RecentActivity { get; set; } = new List<ActivityViewModel>();

        // Add user lists for clickable cards
        public IList<UserViewModel> AllUsers { get; set; } = new List<UserViewModel>();
        public IList<UserViewModel> ActiveUsersList { get; set; } = new List<UserViewModel>();
        public IList<UserViewModel> ContentCreatorsList { get; set; } = new List<UserViewModel>();
        public IList<UserViewModel> ReadersOnlyList { get; set; } = new List<UserViewModel>();
    }

    public class UserContributionViewModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public int ArticlesCount { get; set; }
        public int CommentsCount { get; set; }
        public int LikesCount { get; set; }
        public int TotalEngagement => ArticlesCount + CommentsCount + LikesCount;
    }

    public class ActivityViewModel
    {
        public string Type { get; set; }
        public string Title { get; set; }
        public string UserName { get; set; }
        public DateTime Date { get; set; }
    }

    public class ChartDataViewModel
    {
        public List<int> UserRoleData { get; set; } = new List<int>();
        public List<string> UserRoleLabels { get; set; } = new List<string>();

        public List<int> MonthlyArticleData { get; set; } = new List<int>();
        public List<string> MonthlyArticleLabels { get; set; } = new List<string>();

        public List<int> WeeklyCommentData { get; set; } = new List<int>();
        public List<string> WeeklyCommentLabels { get; set; } = new List<string>();

        public List<int> DailyLikeData { get; set; } = new List<int>();
        public List<string> DailyLikeLabels { get; set; } = new List<string>();

        public List<int> MonthlySignupData { get; set; } = new List<int>();
        public List<int> MonthlyLoginData { get; set; } = new List<int>();
        public List<string> MonthlyActivityLabels { get; set; } = new List<string>();
    }
}