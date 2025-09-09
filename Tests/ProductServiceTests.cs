using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SalesManagerApp.Data;
using SalesManagerApp.Models;
using SalesManagerApp.Services;
using Xunit;

namespace SalesManagerApp.Tests
{
    public class ProductServiceTests
    {
        private async Task<AppDbContext> CreateContextAsync()
        {
            var conn = new SqliteConnection("Filename=:memory:");
            conn.Open();
            var opts = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
            var db = new AppDbContext(opts);
            await db.Database.EnsureCreatedAsync();
            db.Products.Add(new Product { Code = "T1", Name = "Test1", Brand = "B1", Category = "C1", Price = 10, Stock = 5 });
            await db.SaveChangesAsync();
            return db;
        }

        [Fact]
        public async Task CanGetProductsPaged()
        {
            var db = await CreateContextAsync();
            var svc = new ProductService(db);
            var (items, total) = await svc.GetProductsPagedAsync(new ProductQueryOptions { Page = 1, PageSize = 10 });
            Assert.True(total >= 1);
            Assert.NotEmpty(items);
        }

        [Fact]
        public async Task CanCreateAndDeleteProduct()
        {
            var db = await CreateContextAsync();
            var svc = new ProductService(db);
            var p = new Product { Code = "T2", Name = "Test2", Brand = "B2", Category = "C2", Price = 20, Stock = 3 };
            var created = await svc.CreateAsync(p);
            Assert.True(created.Id > 0);
            var loaded = await svc.GetByIdAsync(created.Id);
            Assert.NotNull(loaded);
            await svc.DeleteAsync(created.Id);
            var after = await svc.GetByIdAsync(created.Id);
            Assert.Null(after);
        }
    }
}

