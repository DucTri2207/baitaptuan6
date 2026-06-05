using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace TriPha_w345_s2.Models
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await context.Database.MigrateAsync();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await EnsureRoleAsync(roleManager, SD.Role_Admin);
            await EnsureRoleAsync(roleManager, SD.Role_Member);

            await EnsureUserAsync(
                userManager,
                SD.AdminUserName,
                SD.AdminEmail,
                SD.AdminPassword,
                "Administrator",
                "Admin account",
                SD.Role_Admin);

            await EnsureUserAsync(
                userManager,
                SD.MemberUserName,
                SD.MemberEmail,
                SD.MemberPassword,
                "Sample Member",
                "Member account",
                SD.Role_Member);
        }

        private static async Task EnsureRoleAsync(RoleManager<IdentityRole> roleManager, string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(roleName));
                ThrowIfFailed(result, $"Cannot create role '{roleName}'.");
            }
        }

        private static async Task EnsureUserAsync(
            UserManager<ApplicationUser> userManager,
            string userName,
            string email,
            string password,
            string fullName,
            string address,
            string roleName)
        {
            var user = await userManager.FindByNameAsync(userName)
                ?? await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = userName,
                    Email = email,
                    EmailConfirmed = true,
                    FullName = fullName,
                    Address = address
                };

                var createResult = await userManager.CreateAsync(user, password);
                ThrowIfFailed(createResult, $"Cannot create seed user '{userName}'.");
            }
            else
            {
                var changed = false;

                if (user.UserName != userName)
                {
                    user.UserName = userName;
                    changed = true;
                }

                if (user.Email != email)
                {
                    user.Email = email;
                    changed = true;
                }

                if (!user.EmailConfirmed)
                {
                    user.EmailConfirmed = true;
                    changed = true;
                }

                if (string.IsNullOrWhiteSpace(user.FullName))
                {
                    user.FullName = fullName;
                    changed = true;
                }

                if (string.IsNullOrWhiteSpace(user.Address))
                {
                    user.Address = address;
                    changed = true;
                }

                if (changed)
                {
                    var updateResult = await userManager.UpdateAsync(user);
                    ThrowIfFailed(updateResult, $"Cannot update seed user '{userName}'.");
                }
            }

            if (!await userManager.IsInRoleAsync(user, roleName))
            {
                var roleResult = await userManager.AddToRoleAsync(user, roleName);
                ThrowIfFailed(roleResult, $"Cannot add user '{userName}' to role '{roleName}'.");
            }
        }

        private static void ThrowIfFailed(IdentityResult result, string message)
        {
            if (result.Succeeded)
            {
                return;
            }

            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"{message} {errors}");
        }
    }
}
