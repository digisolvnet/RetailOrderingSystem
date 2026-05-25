using Microsoft.EntityFrameworkCore;
using RetailOrder.Core.Entities;
using RetailOrder.Core.Enums;
using RetailOrder.Infrastructure.Data;
using System.Linq;
using System.Threading.Tasks;

namespace RetailOrder.Api.Data
{
    public static class DbInitializer
    {
        public static async Task SeedUsersAsync(ApplicationDbContext context)
        {
            await context.Database.MigrateAsync();

            if (!context.Users.Any(u => u.Username == "admin"))
            {
                var adminPassword = BCrypt.Net.BCrypt.HashPassword("Admin@123");
                var staffPassword = BCrypt.Net.BCrypt.HashPassword("Staff@123");
                var userPassword = BCrypt.Net.BCrypt.HashPassword("User@123");

                context.Users.AddRange(
                    new User { Username = "admin", Email = "admin@demo.com", PasswordHash = adminPassword, Role = UserRole.Admin },
                    new User { Username = "staff", Email = "staff@demo.com", PasswordHash = staffPassword, Role = UserRole.Staff },
                    new User { Username = "user", Email = "user@demo.com", PasswordHash = userPassword, Role = UserRole.Customer }
                );

                await context.SaveChangesAsync();
            }
        }
    }
}
