using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using KnowledgeSharingPortal.Models.Entities;

namespace KnowledgeSharingPortal.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var services = scope.ServiceProvider;

            var context = services.GetRequiredService<ApplicationDbContext>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            // Create roles - ensure "User" is always created first as default role
            string[] roleNames = { "User", "Admin", "Moderator", "Guest" };
            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Create admin user
            var adminUser = await userManager.FindByEmailAsync("admin@knowledgesharing.com");
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin@knowledgesharing.com",
                    Email = "admin@knowledgesharing.com",
                    FirstName = "System",
                    LastName = "Administrator",
                    EmailConfirmed = true
                };

                var createAdmin = await userManager.CreateAsync(adminUser, "Admin123!");
                if (createAdmin.Succeeded)
                {
                    await userManager.AddToRolesAsync(adminUser, new[] { "Admin", "User" });
                }
            }

            // Create moderator user
            var moderatorUser = await userManager.FindByEmailAsync("moderator@example.com");
            if (moderatorUser == null)
            {
                moderatorUser = new ApplicationUser
                {
                    UserName = "moderator@example.com",
                    Email = "moderator@example.com",
                    FirstName = "Content",
                    LastName = "Moderator",
                    EmailConfirmed = true
                };

                var createModerator = await userManager.CreateAsync(moderatorUser, "Moderator123!");
                if (createModerator.Succeeded)
                {
                    await userManager.AddToRolesAsync(moderatorUser, new[] { "Moderator", "User" });
                }
            }

            // Create sample user
            var sampleUser = await userManager.FindByEmailAsync("user@example.com");
            if (sampleUser == null)
            {
                sampleUser = new ApplicationUser
                {
                    UserName = "user@example.com",
                    Email = "user@example.com",
                    FirstName = "John",
                    LastName = "Doe",
                    EmailConfirmed = true
                };

                var createUser = await userManager.CreateAsync(sampleUser, "User123!");
                if (createUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(sampleUser, "User");
                }
            }

            await context.SaveChangesAsync();
        }
    }
}