using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SalesManagerApp.Data;
using SalesManagerApp.Models;

namespace SalesManagerApp.Services
{
    public class ProductQueryOptions
    {
        public string? Search { get; set; }
        public string? Brand { get; set; }
        public string? Category { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? MinStock { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }

    public class ProductService
    {
        private readonly AppDbContext _db;

        public ProductService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<(IEnumerable<Product> Items, int Total)> GetProductsPagedAsync(ProductQueryOptions options)
        {
            var query = _db.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(options.Search))
            {
                var s = options.Search.Trim().ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(s) || p.Code.ToLower().Contains(s) || p.Brand.ToLower().Contains(s));
            }

            if (!string.IsNullOrWhiteSpace(options.Brand)) query = query.Where(p => p.Brand == options.Brand);
            if (!string.IsNullOrWhiteSpace(options.Category)) query = query.Where(p => p.Category == options.Category);
            if (options.MinPrice.HasValue) query = query.Where(p => p.Price >= options.MinPrice.Value);
            if (options.MaxPrice.HasValue) query = query.Where(p => p.Price <= options.MaxPrice.Value);
            if (options.MinStock.HasValue) query = query.Where(p => p.Stock >= options.MinStock.Value);

            var total = await query.CountAsync();
            var items = await query
                .OrderBy(p => p.Name)
                .Skip((options.Page - 1) * options.PageSize)
                .Take(options.PageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task<Product> CreateAsync(Product p)
        {
            p.CreatedAt = DateTime.UtcNow;
            p.UpdatedAt = DateTime.UtcNow;
            _db.Products.Add(p);
            await _db.SaveChangesAsync();
            return p;
        }

        public async Task<Product?> GetByIdAsync(int id) => await _db.Products.FindAsync(id);

        public async Task UpdateAsync(Product p)
        {
            var existing = await _db.Products.FindAsync(p.Id);
            if (existing == null) throw new InvalidOperationException("Product not found");
            existing.Name = p.Name;
            existing.Brand = p.Brand;
            existing.Category = p.Category;
            existing.Price = p.Price;
            existing.Stock = p.Stock;
            existing.MinStock = p.MinStock;
            existing.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _db.Products.FindAsync(id);
            if (existing == null) throw new InvalidOperationException("Product not found");
            _db.Products.Remove(existing);
            await _db.SaveChangesAsync();
        }

        public async Task ImportCsvAsync(string csv, int? userId = null)
        {
            using var reader = new System.IO.StringReader(csv);
            var header = await reader.ReadLineAsync();
            if (header == null) return;

            while (true)
            {
                var line = await reader.ReadLineAsync();
                if (line == null) break;
                var parts = line.Split(',');
                if (parts.Length < 6) continue;
                var code = parts[0].Trim();
                var name = parts[1].Trim();
                var brand = parts[2].Trim();
                var category = parts[3].Trim();
                if (!decimal.TryParse(parts[4], out var price)) price = 0;
                if (!int.TryParse(parts[5], out var stock)) stock = 0;
                var existing = await _db.Products.FirstOrDefaultAsync(p => p.Code == code);
                if (existing == null)
                {
                    var p = new Product { Code = code, Name = name, Brand = brand, Category = category, Price = price, Stock = stock };
                    _db.Products.Add(p);
                }
                else
                {
                    existing.Name = name;
                    existing.Brand = brand;
                    existing.Category = category;
                    existing.Price = price;
                    existing.Stock = stock;
                    existing.UpdatedAt = DateTime.UtcNow;
                }
            }

            await _db.SaveChangesAsync();
        }

        public async Task<string> ExportCsvAsync()
        {
            var products = await _db.Products.OrderBy(p => p.Code).ToListAsync();
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Code,Name,Brand,Category,Price,Stock,MinStock");
            foreach (var p in products)
            {
                sb.AppendLine($"{EscapeCsv(p.Code)},{EscapeCsv(p.Name)},{EscapeCsv(p.Brand)},{EscapeCsv(p.Category)},{p.Price},{p.Stock},{p.MinStock}");
            }
            return sb.ToString();

            static string EscapeCsv(string v)
            {
                if (v.Contains(',') || v.Contains('"') || v.Contains('\n'))
                {
                    return $"\"{v.Replace("\"", "\"\"")}\"";
                }
                return v;
            }
        }
    }
}
