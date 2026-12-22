using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RetailOrder.Core.Entities;
using RetailOrder.Core.Enums;
using RetailOrder.Infrastructure.Data;
using System.Linq;
using System.Threading.Tasks;

namespace RetailOrder.Api.Data
{
    public static class DbInitializer
    {
        public static async Task SeedUsersAsync(ApplicationDbContext context, IConfiguration configuration)
        {
            await context.Database.MigrateAsync();

            await context.Database.ExecuteSqlRawAsync(@"
IF COL_LENGTH('Orders', 'TokenNumber') IS NULL
BEGIN
    ALTER TABLE Orders ADD TokenNumber INT NOT NULL CONSTRAINT DF_Orders_TokenNumber DEFAULT 0;
END
");

            await context.Database.ExecuteSqlRawAsync(@"
IF EXISTS (SELECT 1 FROM Orders WHERE TokenNumber = 0)
BEGIN
    DECLARE @maxToken INT = (SELECT ISNULL(MAX(TokenNumber), 0) FROM Orders);
    ;WITH Numbered AS (
        SELECT Id, ROW_NUMBER() OVER (ORDER BY Id) AS rn
        FROM Orders
        WHERE TokenNumber = 0
    )
    UPDATE o
    SET o.TokenNumber = @maxToken + n.rn
    FROM Orders o
    INNER JOIN Numbered n ON o.Id = n.Id;
END
");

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

            var newCategories = new[]
            {
                new Category { Name = "Momos", Description = "Steamed & fried momos" },
                new Category { Name = "Noodles", Description = "Hot & spicy noodles" },
                new Category { Name = "Chap", Description = "Soya chap & rolls" },
                new Category { Name = "Meals", Description = "Combo meals & platters" }
            };

            foreach (var cat in newCategories)
            {
                if (!context.Categories.Any(c => c.Name == cat.Name))
                {
                    context.Categories.Add(cat);
                }
            }
            await context.SaveChangesAsync();

            var defaultShopName = (configuration["StoreConfig:ShopName"] ?? "RetailOrder").Replace("'", "''");
            var defaultCurrency = (configuration["StoreConfig:CurrencyCode"] ?? "USD").Replace("'", "''");

            await context.Database.ExecuteSqlRawAsync(@"
IF OBJECT_ID('StoreSettings', 'U') IS NULL
BEGIN
    CREATE TABLE StoreSettings (
        Id INT NOT NULL PRIMARY KEY,
        ShopName NVARCHAR(100) NOT NULL DEFAULT 'RetailOrder',
        CurrencyCode NVARCHAR(10) NOT NULL
    );
END
");

            await context.Database.ExecuteSqlRawAsync($@"
IF COL_LENGTH('StoreSettings', 'ShopName') IS NULL
BEGIN
    ALTER TABLE StoreSettings ADD ShopName NVARCHAR(100) NOT NULL CONSTRAINT DF_StoreSettings_ShopName DEFAULT N'{defaultShopName}';
END
");

            await context.Database.ExecuteSqlRawAsync($@"
IF NOT EXISTS (SELECT 1 FROM StoreSettings WHERE Id = 1)
BEGIN
    INSERT INTO StoreSettings (Id, ShopName, CurrencyCode) VALUES (1, N'{defaultShopName}', N'{defaultCurrency}');
END
");
        }
    }
}
