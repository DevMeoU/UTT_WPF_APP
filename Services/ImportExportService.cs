using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CsvHelper;
using Microsoft.EntityFrameworkCore;
using SalesManagerApp.Data;
using SalesManagerApp.Models;

namespace SalesManagerApp.Services
{
    public class ImportExportService
    {
        private readonly AppDbContext _db;

        public ImportExportService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<string> ExportProductsCsvAsync()
        {
            var items = await _db.Products.AsNoTracking().ToListAsync();
            var file = Path.Combine(Path.GetTempPath(), $"products_{System.DateTime.UtcNow:yyyyMMddHHmmss}.csv");
            using var writer = new StreamWriter(file);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
            csv.WriteRecords(items);
            return file;
        }

        public async Task ImportProductsCsvAsync(Stream csvStream)
        {
            using var reader = new StreamReader(csvStream);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            var records = csv.GetRecords<Product>().ToList();
            _db.Products.AddRange(records);
            await _db.SaveChangesAsync();
        }
    }
}
