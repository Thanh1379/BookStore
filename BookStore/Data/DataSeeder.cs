using BookStore.Models.Entities;

using Microsoft.CodeAnalysis.FlowAnalysis.DataFlow;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAdminUserAsync(IServiceProvider serviceProvider)
        {
            ApplicationDbContext context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            IConfiguration configuration = serviceProvider.GetRequiredService<IConfiguration>();

            string? adminEmail = configuration["Admin:Email"];
            string? adminPassword = configuration["Admin:Password"];

            if (adminEmail == null || adminPassword == null)
            {
                throw new InvalidOperationException("Admin email or password is not configured.");
            }
            // Ensure Roles exist
            string[] roleNames = { "Admin", "User" };
            foreach (var roleName in roleNames)
            {
                if (!await context.Roles.AnyAsync(r => r.Name == roleName))
                {
                    context.Roles.Add(new Role
                    {
                        Name = roleName,
                        DisplayName = roleName == "Admin" ? "Quản trị viên" : "Khách hàng",
                        Description = $"Quyền {roleName}"
                    });
                }
            }
            await context.SaveChangesAsync();

            Role? adminRole = await context.Roles.Include(r => r.RolePermissions).FirstOrDefaultAsync(r => r.Name == "Admin");
            if (adminRole != null)
            {
                var allPermissions = await context.Permissions.ToListAsync();
                bool hasMissingPermissions = false;
                foreach (var perm in allPermissions)
                {
                    if (!adminRole.RolePermissions.Any(rp => rp.PermissionId == perm.Id))
                    {
                        adminRole.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, PermissionId = perm.Id });
                        hasMissingPermissions = true;
                    }
                }
                
                if (hasMissingPermissions) 
                {
                    await context.SaveChangesAsync();
                }
            }

            bool hasAdminUser = await context.Users.AnyAsync(u => u.Email == adminEmail);
            if (!hasAdminUser)
            {
                User adminUser = new User
                {
                    Username = adminEmail,
                    Email = adminEmail,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword),
                };
                
                if (adminRole != null)
                {
                    adminUser.UserRoles.Add(new UserRole { Role = adminRole, User = adminUser });
                }

                context.Users.Add(adminUser);
                await context.SaveChangesAsync();
            }
        }
    }
}
