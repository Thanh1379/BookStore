using BookStore.Models.Entities;
using BookStore.Models.Enum;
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
            bool hasAdminUser = await context.Users.AnyAsync(u => u.Email == adminEmail);
            if (!hasAdminUser)
            {
                User adminUser = new User
                {
                    Username = adminEmail,
                    Email = adminEmail,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword),
                    Role = UserRole.Admin,
                };
                context.Users.Add(adminUser);
                await context.SaveChangesAsync();
            }
        }
    }
}
