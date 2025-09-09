using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SalesManagerApp.Data;
using SalesManagerApp.Models;
using SalesManagerApp.Services;
using Xunit;

namespace SalesManagerApp.Tests
{
    public class AuthServiceTests
    {
        private async Task<AppDbContext> CreateContextAsync()
        {
            var conn = new SqliteConnection("Filename=:memory:");
            conn.Open();
            var opts = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
            var db = new AppDbContext(opts);
            await db.Database.EnsureCreatedAsync();
            db.Users.Add(new User { Username = "admin", PasswordHash = ComputeHash("secret"), Role = Role.Admin, FullName = "Admin" });
            await db.SaveChangesAsync();
            return db;
        }

        private static string ComputeHash(string pwd)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var b = System.Text.Encoding.UTF8.GetBytes(pwd);
            return System.Convert.ToBase64String(sha.ComputeHash(b));
        }

        [Fact]
        public async Task Login_Succeeds_WithCorrectPassword()
        {
            var db = await CreateContextAsync();
            var svc = new AuthService(db);
            var (ok, msg) = await svc.LoginAsync("admin", "secret");
            Assert.True(ok);
            Assert.Equal("Đăng nhập thành công", msg);
        }

        [Fact]
        public async Task Login_Fails_WithWrongPassword()
        {
            var db = await CreateContextAsync();
            var svc = new AuthService(db);
            var (ok, msg) = await svc.LoginAsync("admin", "wrong");
            Assert.False(ok);
            Assert.Equal("Sai mật khẩu", msg);
        }
    }
}
