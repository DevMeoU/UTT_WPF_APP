using System.IO;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SalesManagerApp.Data;
using SalesManagerApp.Models;
using SalesManagerApp.Services;
using Xunit;

namespace SalesManagerApp.Tests
{
    public class ImportExportTests
    {
        private async Task<AppDbContext> CreateContextAsync()
        {
            var conn = new SqliteConnection("Filename=:memory:");
            conn.Open();
            var opts = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
            var db = new AppDbContext(opts);
            await db.Database.EnsureCreatedAsync();
            db.Products.Add(new Product { SKU = "I1", Name = "Import1", Price = 1.2m, Stock = 2 });
            await db.SaveChangesAsync();
            return db;
        }

        [Fact]
        public async Task ExportImport_Works_FileBacked()
        {
            var db = await CreateContextAsync();
            var svc = new ImportExportService(db);
            var path = await svc.ExportProductsCsvAsync();
            Assert.True(File.Exists(path));

            // Clear DB
            db.Products.RemoveRange(db.Products);
            await db.SaveChangesAsync();

            using var fs = File.OpenRead(path);
            await svc.ImportProductsCsvAsync(fs);

            var p = await db.Products.FirstOrDefaultAsync(x => x.SKU == "I1");
            Assert.NotNull(p);
        }
    }
}
