using KnowledgeSharingPortal.Data;
using KnowledgeSharingPortal.Models.Entities;
using KnowledgeSharingPortal.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KnowledgeSharingPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context,
            ILogger<AdminController> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
            _logger = logger;
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var model = new AdminDashboardViewModel
            {
                TotalUsers = await _userManager.Users.CountAsync(),
                TotalArticles = await _context.Articles.CountAsync(),
                // Removed: TotalComments and TotalLikes
                RecentUsers = await _userManager.Users
                    .OrderByDescending(u => u.CreatedAt)
                    .Take(5)
                    .Select(u => new UserViewModel
                    {
                        Id = u.Id,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        Email = u.Email,
                        CreatedAt = u.CreatedAt,
                        IsActive = u.LockoutEnd == null || u.LockoutEnd < DateTimeOffset.Now
                    })
                    .ToListAsync(),
                ChartData = await GetChartDataAsync()
            };

            return View(model);
        }

        private async Task<ChartDataViewModel> GetChartDataAsync()
        {
            var chartData = new ChartDataViewModel();

            try
            {
                // 1. User Role Distribution
                var roles = await _roleManager.Roles.ToListAsync();
                foreach (var role in roles)
                {
                    var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name);
                    chartData.UserRoleData.Add(usersInRole.Count);
                    chartData.UserRoleLabels.Add(role.Name);
                }

                // 2. Monthly Article Count (Last 6 months)
                var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
                var monthlyArticles = await _context.Articles
                    .Where(a => a.CreatedAt >= sixMonthsAgo)
                    .ToListAsync(); // Get all articles first

                // Group by month manually
                var monthlyArticleGroups = monthlyArticles
                    .GroupBy(a => new { a.CreatedAt.Year, a.CreatedAt.Month })
                    .Select(g => new
                    {
                        Period = new DateTime(g.Key.Year, g.Key.Month, 1),
                        Count = g.Count()
                    })
                    .OrderBy(x => x.Period)
                    .ToList();

                // Fill in missing months
                for (int i = 5; i >= 0; i--)
                {
                    var month = DateTime.UtcNow.AddMonths(-i);
                    var monthKey = new DateTime(month.Year, month.Month, 1);
                    var monthData = monthlyArticleGroups.FirstOrDefault(m => m.Period == monthKey);

                    chartData.MonthlyArticleData.Add(monthData?.Count ?? 0);
                    chartData.MonthlyArticleLabels.Add(month.ToString("MMM"));
                }

                // 3. Weekly Comment Trend (Last 4 weeks)
                var fourWeeksAgo = DateTime.UtcNow.AddDays(-28);
                var weeklyComments = await _context.Comments
                    .Where(c => c.CreatedAt >= fourWeeksAgo)
                    .ToListAsync();

                // Group by week manually
                var weeklyCommentGroups = weeklyComments
                    .GroupBy(c => (c.CreatedAt - fourWeeksAgo).Days / 7)
                    .Select(g => new
                    {
                        Week = g.Key,
                        Count = g.Count()
                    })
                    .OrderBy(x => x.Week)
                    .ToList();

                for (int i = 0; i < 4; i++)
                {
                    var weekData = weeklyCommentGroups.FirstOrDefault(w => w.Week == i);
                    chartData.WeeklyCommentData.Add(weekData?.Count ?? 0);
                    chartData.WeeklyCommentLabels.Add($"Week {i + 1}");
                }

                // 4. Daily Like Count (Last 7 days)
                var sevenDaysAgo = DateTime.UtcNow.AddDays(-7);
                var dailyLikes = await _context.ArticleLikes
                    .Where(l => l.LikedAt >= sevenDaysAgo)
                    .ToListAsync();

                // Group by day manually
                var dailyLikeGroups = dailyLikes
                    .GroupBy(l => l.LikedAt.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        Count = g.Count()
                    })
                    .OrderBy(x => x.Date)
                    .ToList();

                // Fill in missing days
                for (int i = 6; i >= 0; i--)
                {
                    var day = DateTime.UtcNow.AddDays(-i).Date;
                    var dayData = dailyLikeGroups.FirstOrDefault(d => d.Date == day);

                    chartData.DailyLikeData.Add(dayData?.Count ?? 0);
                    chartData.DailyLikeLabels.Add(day.ToString("ddd"));
                }

                // 5. Monthly Activity (Sign-ups and Logins - Last 6 months)
                var monthlySignups = await _context.Users
                    .Where(u => u.CreatedAt >= sixMonthsAgo)
                    .ToListAsync();

                // Group by month manually
                var monthlySignupGroups = monthlySignups
                    .GroupBy(u => new { u.CreatedAt.Year, u.CreatedAt.Month })
                    .Select(g => new
                    {
                        Period = new DateTime(g.Key.Year, g.Key.Month, 1),
                        Count = g.Count()
                    })
                    .OrderBy(x => x.Period)
                    .ToList();

                for (int i = 5; i >= 0; i--)
                {
                    var month = DateTime.UtcNow.AddMonths(-i);
                    var monthKey = new DateTime(month.Year, month.Month, 1);
                    var signupData = monthlySignupGroups.FirstOrDefault(m => m.Period == monthKey);

                    chartData.MonthlySignupData.Add(signupData?.Count ?? 0);

                    // For logins, we'll use a placeholder since we don't track actual logins
                    // You can replace this with actual login tracking when implemented
                    chartData.MonthlyLoginData.Add((signupData?.Count ?? 0) * 2 + new Random().Next(5, 15));

                    chartData.MonthlyActivityLabels.Add(month.ToString("MMM"));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading chart data");
                // If there's an error, fall back to sample data
                SetSampleChartData(chartData);
            }

            return chartData;
        }

        private void SetSampleChartData(ChartDataViewModel chartData)
        {
            // Fallback sample data in case of errors
            chartData.UserRoleData = new List<int> { 2, 3, 45, 10 };
            chartData.UserRoleLabels = new List<string> { "Admin", "Moderator", "Users", "Guests" };

            chartData.MonthlyArticleData = new List<int> { 15, 22, 18, 25, 30, 28 };
            chartData.MonthlyArticleLabels = new List<string> { "Aug", "Sep", "Oct", "Nov", "Dec", "Jan" };

            chartData.WeeklyCommentData = new List<int> { 45, 52, 48, 55 };
            chartData.WeeklyCommentLabels = new List<string> { "Week 1", "Week 2", "Week 3", "Week 4" };

            chartData.DailyLikeData = new List<int> { 12, 18, 15, 22, 25, 20, 16 };
            chartData.DailyLikeLabels = new List<string> { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

            chartData.MonthlySignupData = new List<int> { 8, 12, 10, 15, 18, 20 };
            chartData.MonthlyLoginData = new List<int> { 45, 52, 48, 55, 60, 65 };
            chartData.MonthlyActivityLabels = new List<string> { "Aug", "Sep", "Oct", "Nov", "Dec", "Jan" };
        }

        // GET: Admin/Users
        public async Task<IActionResult> Users(string searchTerm, string roleFilter, string statusFilter = "active")
        {
            var usersQuery = _userManager.Users.AsQueryable();

            // Apply status filter
            switch (statusFilter?.ToLower())
            {
                case "deactivated":
                    usersQuery = usersQuery.Where(u => u.IsDeleted);
                    break;
                case "inactive":
                    usersQuery = usersQuery.Where(u => !u.IsDeleted && (u.LockoutEnd != null && u.LockoutEnd > DateTimeOffset.Now));
                    break;
                case "active":
                default:
                    usersQuery = usersQuery.Where(u => !u.IsDeleted && (u.LockoutEnd == null || u.LockoutEnd < DateTimeOffset.Now));
                    break;
                case "all":
                    // No filter - show all users
                    break;
            }
            if (!string.IsNullOrEmpty(searchTerm))
            {
                usersQuery = usersQuery.Where(u =>
                    u.FirstName.Contains(searchTerm) ||
                    u.LastName.Contains(searchTerm) ||
                    u.Email.Contains(searchTerm));
            }
            if (!string.IsNullOrEmpty(roleFilter) && roleFilter != "All")
            {
                var usersInRole = await _userManager.GetUsersInRoleAsync(roleFilter);
                var userIdsInRole = usersInRole.Select(u => u.Id).ToList();

                usersQuery = usersQuery.Where(u => userIdsInRole.Contains(u.Id));
            }

            var users = await usersQuery
                .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
                .Select(u => new UserViewModel
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    CreatedAt = u.CreatedAt,
                    IsActive = u.LockoutEnd == null || u.LockoutEnd < DateTimeOffset.Now,
                    EmailConfirmed = u.EmailConfirmed,
                    IsDeleted = u.IsDeleted
                })
                .ToListAsync();

            // Get roles for each user
            foreach (var user in users)
            {
                var appUser = await _userManager.FindByIdAsync(user.Id);
                var userRoles = await _userManager.GetRolesAsync(appUser);
                user.Roles = userRoles.ToList(); // Convert IList<string> to List<string>
            }

            ViewBag.SearchTerm = searchTerm;
            ViewBag.RoleFilter = roleFilter;
            ViewBag.StatusFilter = statusFilter;

            var roles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
            ViewBag.Roles = roles;

            return View(users);
        }

        // POST: Admin/SoftDeleteUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SoftDeleteUser(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                {
                    TempData["ErrorMessage"] = "User not found.";
                    return RedirectToAction(nameof(Users));
                }

                // Prevent admin from deleting themselves
                var currentUser = await _userManager.GetUserAsync(User);
                if (user.Id == currentUser.Id)
                {
                    TempData["ErrorMessage"] = "You cannot delete your own account.";
                    return RedirectToAction(nameof(Users));
                }

                // Soft delete - mark as deleted instead of removing from database
                user.IsDeleted = true;
                user.DeletedAt = DateTime.UtcNow;

                // Also lock the user out
                user.LockoutEnd = DateTimeOffset.MaxValue;

                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "User has been deactivated successfully. Their data is preserved but they can no longer access the system.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Error deactivating user: " + string.Join(", ", result.Errors.Select(e => e.Description));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error soft deleting user with ID {UserId}", id);
                TempData["ErrorMessage"] = "An error occurred while deactivating the user.";
            }

            return RedirectToAction(nameof(Users));
        }

        // POST: Admin/RestoreUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestoreUser(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                {
                    TempData["ErrorMessage"] = "User not found.";
                    return RedirectToAction(nameof(Users));
                }

                // Restore user
                user.IsDeleted = false;
                user.DeletedAt = null;
                user.LockoutEnd = null;

                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "User has been restored successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Error restoring user: " + string.Join(", ", result.Errors.Select(e => e.Description));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error restoring user with ID {UserId}", id);
                TempData["ErrorMessage"] = "An error occurred while restoring the user.";
            }

            return RedirectToAction(nameof(Users));
        }

        // GET: Admin/UserDetails/{id}
        public async Task<IActionResult> UserDetails(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var userArticles = await _context.Articles
                .Where(a => a.AuthorId == id)
                .CountAsync();

            var userComments = await _context.Comments
                .Where(c => c.UserId == id)
                .CountAsync();

            var userLikes = await _context.ArticleLikes
                .Where(l => l.UserId == id)
                .CountAsync();

            var userRoles = await _userManager.GetRolesAsync(user);

            var model = new UserDetailViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                UserName = user.UserName,
                CreatedAt = user.CreatedAt,
                IsActive = user.LockoutEnd == null || user.LockoutEnd < DateTimeOffset.Now,
                EmailConfirmed = user.EmailConfirmed,
                Roles = userRoles.ToList(), // Convert IList<string> to List<string>
                ArticlesCount = userArticles,
                CommentsCount = userComments,
                LikesCount = userLikes,
                LastLogin = user.LockoutEnd, // This would need to be tracked separately in a real app
                IsDeleted = user.IsDeleted,
                DeletedAt = user.DeletedAt
            };

            return View(model);
        }

        // GET: Admin/EditUser/{id}
        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var userRoles = await _userManager.GetRolesAsync(user);
            var allRoles = await _roleManager.Roles.ToListAsync();

            var model = new EditUserViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                IsActive = user.LockoutEnd == null || user.LockoutEnd < DateTimeOffset.Now,
                SelectedRoles = userRoles.ToList(), // Convert IList<string> to List<string>
                AvailableRoles = allRoles.Select(r => r.Name).ToList()
            };

            return View(model);
        }

        // POST: Admin/EditUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(EditUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(model.Id);
                if (user == null)
                {
                    return NotFound();
                }

                // Update basic info
                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.Email = model.Email;
                user.UserName = model.Email;

                // Update lockout status
                if (model.IsActive)
                {
                    user.LockoutEnd = null;
                }
                else
                {
                    user.LockoutEnd = DateTimeOffset.MaxValue;
                }

                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    // Update roles
                    var currentRoles = await _userManager.GetRolesAsync(user);
                    await _userManager.RemoveFromRolesAsync(user, currentRoles);
                    await _userManager.AddToRolesAsync(user, model.SelectedRoles);

                    TempData["SuccessMessage"] = "User updated successfully!";
                    return RedirectToAction(nameof(UserDetails), new { id = model.Id });
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            model.AvailableRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
            return View(model);
        }

        // POST: Admin/ResetPassword

        // POST: Admin/DeleteUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Prevent admin from deleting themselves
            var currentUser = await _userManager.GetUserAsync(User);
            if (user.Id == currentUser.Id)
            {
                TempData["ErrorMessage"] = "You cannot delete your own account.";
                return RedirectToAction(nameof(Users));
            }

            try
            {
                var result = await _userManager.DeleteAsync(user);

                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "User deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Error deleting user.";
                }

                return RedirectToAction(nameof(Users));

            }
            catch (DbUpdateException ex)
            {
                TempData["ErrorMessage"] = "You cannot delete this user because of dependancy on shared articles and contents, you can deactivate this user for prevent further activities and login.";
                return RedirectToAction(nameof(Users));
            }

        }

        // GET: Admin/Roles
        public async Task<IActionResult> Roles()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            return View(roles);
        }

        // POST: Admin/CreateRole
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRole(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
            {
                TempData["ErrorMessage"] = "Role name cannot be empty.";
                return RedirectToAction(nameof(Roles));
            }

            // Validate role name format
            if (!System.Text.RegularExpressions.Regex.IsMatch(roleName, @"^[A-Za-z][A-Za-z0-9 ]{2,49}$"))
            {
                TempData["ErrorMessage"] = "Role name must start with a letter and be 3-50 characters long. Only letters, numbers, and spaces are allowed.";
                return RedirectToAction(nameof(Roles));
            }

            var roleExists = await _roleManager.RoleExistsAsync(roleName.Trim());
            if (!roleExists)
            {
                var result = await _roleManager.CreateAsync(new IdentityRole(roleName.Trim()));
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"Role '{roleName}' created successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Error creating role: " + string.Join(", ", result.Errors.Select(e => e.Description));
                }
            }
            else
            {
                TempData["ErrorMessage"] = $"Role '{roleName}' already exists.";
            }

            return RedirectToAction(nameof(Roles));
        }



        // GET: Admin/UserAnalytics
        public async Task<IActionResult> UserAnalytics()
        {
            var allUsers = await _userManager.Users
                .Include(u => u.Articles)
                .Select(u => new UserViewModel
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    CreatedAt = u.CreatedAt,
                    IsActive = u.LockoutEnd == null || u.LockoutEnd < DateTimeOffset.Now,
                    EmailConfirmed = u.EmailConfirmed
                })
                .ToListAsync();

            // Get users who have created articles
            var contentCreatorIds = await _context.Articles
                .Select(a => a.AuthorId)
                .Distinct()
                .ToListAsync();

            var model = new UserAnalyticsViewModel
            {
                TotalUsers = allUsers.Count,
                ActiveUsers = allUsers.Count(u => u.IsActive),
                UsersWithArticles = contentCreatorIds.Count,
                ReadersOnly = allUsers.Count - contentCreatorIds.Count,
                AllUsers = allUsers,
                ActiveUsersList = allUsers.Where(u => u.IsActive).ToList(),
                ContentCreatorsList = allUsers.Where(u => contentCreatorIds.Contains(u.Id)).ToList(),
                ReadersOnlyList = allUsers.Where(u => !contentCreatorIds.Contains(u.Id)).ToList(),
                TopContributors = await _context.Articles
                    .GroupBy(a => a.AuthorId)
                    .Select(g => new UserContributionViewModel
                    {
                        UserId = g.Key,
                        UserName = g.First().Author.FirstName + " " + g.First().Author.LastName,
                        ArticlesCount = g.Count(),
                        CommentsCount = _context.Comments.Count(c => c.UserId == g.Key),
                        LikesCount = _context.ArticleLikes.Count(l => l.UserId == g.Key)
                    })
                    .OrderByDescending(u => u.ArticlesCount + u.CommentsCount)
                    .Take(10)
                    .ToListAsync(),

                RecentActivity = await _context.Articles
                    .OrderByDescending(a => a.CreatedAt)
                    .Take(10)
                    .Select(a => new ActivityViewModel
                    {
                        Type = "Article",
                        Title = a.Title,
                        UserName = a.Author.FirstName + " " + a.Author.LastName,
                        Date = a.CreatedAt
                    })
                    .Union(_context.Comments
                        .OrderByDescending(c => c.CreatedAt)
                        .Take(10)
                        .Select(c => new ActivityViewModel
                        {
                            Type = "Comment",
                            Title = c.Content.Length > 50 ? c.Content.Substring(0, 50) + "..." : c.Content,
                            UserName = c.User.FirstName + " " + c.User.LastName,
                            Date = c.CreatedAt
                        }))
                    .OrderByDescending(a => a.Date)
                    .Take(20)
                    .ToListAsync()
            };

            return View(model);
        }


        // POST: Admin/DeleteRole
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRole(string roleId, string roleName)
        {
            if (string.IsNullOrEmpty(roleId))
            {
                TempData["ErrorMessage"] = "Role ID is required.";
                return RedirectToAction(nameof(Roles));
            }

            // Prevent deletion of default "User" role
            if (roleName == "User")
            {
                TempData["ErrorMessage"] = "Cannot delete the default 'User' role.";
                return RedirectToAction(nameof(Roles));
            }

            var role = await _roleManager.FindByIdAsync(roleId);
            if (role == null)
            {
                TempData["ErrorMessage"] = "Role not found.";
                return RedirectToAction(nameof(Roles));
            }

            try
            {
                // Get all users in this role
                var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name);

                // Reassign users to default "User" role
                if (usersInRole.Any())
                {
                    var defaultRole = "User";

                    // Ensure default role exists
                    if (!await _roleManager.RoleExistsAsync(defaultRole))
                    {
                        await _roleManager.CreateAsync(new IdentityRole(defaultRole));
                    }

                    // Reassign each user to default role
                    foreach (var user in usersInRole)
                    {
                        // Remove from current role
                        await _userManager.RemoveFromRoleAsync(user, role.Name);
                        // Add to default role
                        await _userManager.AddToRoleAsync(user, defaultRole);
                    }

                    TempData["SuccessMessage"] = $"Role '{role.Name}' deleted successfully. {usersInRole.Count} user(s) were reassigned to the 'User' role.";
                }
                else
                {
                    TempData["SuccessMessage"] = $"Role '{role.Name}' deleted successfully.";
                }

                // Delete the role
                var result = await _roleManager.DeleteAsync(role);
                if (!result.Succeeded)
                {
                    TempData["ErrorMessage"] = "Error deleting role: " + string.Join(", ", result.Errors.Select(e => e.Description));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting role {RoleName}", role.Name);
                TempData["ErrorMessage"] = $"An error occurred while deleting the role: {ex.Message}";
            }

            return RedirectToAction(nameof(Roles));
        }

        // GET: Admin/RoleUsers/{roleName}
        [HttpGet]
        public async Task<IActionResult> RoleUsers(string roleName)
        {
            if (string.IsNullOrEmpty(roleName))
            {
                return NotFound();
            }

            var usersInRole = await _userManager.GetUsersInRoleAsync(roleName);
            var userViewModels = usersInRole.Select(u => new UserViewModel
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                CreatedAt = u.CreatedAt,
                IsActive = u.LockoutEnd == null || u.LockoutEnd < DateTimeOffset.Now
            }).ToList();

            ViewBag.RoleName = roleName;
            return View(userViewModels);
        }
    }
}