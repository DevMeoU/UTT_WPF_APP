using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SalesManagerApp.Models;

namespace SalesManagerApp.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext ctx)
        {
            ctx.Database.Migrate();

            if (!ctx.Users.Any())
            {
                var admin = new User { Username = "admin", PasswordHash = HashPassword("admin123"), Role = Role.Admin, FullName = "Administrator" };
                var staff = new User { Username = "johndoe", PasswordHash = HashPassword("password"), Role = Role.Staff, FullName = "John Doe" };
                ctx.Users.AddRange(admin, staff);
            }

            if (!ctx.Products.Any())
            {
                ctx.Products.AddRange(
                    new Product { Name = "Fogata", SKU = "FG-001", Category = "Outdoor", Brand = "CampCo", Price = 120m, Stock = 25 },
                    new Product { Name = "Aurora Lamp", SKU = "AL-002", Category = "Home", Brand = "Luma", Price = 80m, Stock = 8 },
                    new Product { Name = "Smartphone X", SKU = "SPX-100", Category = "Electronics", Brand = "Zen", Price = 699m, Stock = 120 }
                );
            }

            if (!ctx.Kpis.Any())
            {
                ctx.Kpis.Add(new KPI { Name = "Monthly Sales", Target = 50000, CurrentValue = 24000, Threshold = 10000 });
            }

            ctx.SaveChanges();
        }

        // Async wrapper used by App startup so callers can await/Call GetAwaiter().GetResult()
        public static Task SeedAsync(AppDbContext ctx)
        {
            Seed(ctx);
            return Task.CompletedTask;
        }

        private static string HashPassword(string password)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
