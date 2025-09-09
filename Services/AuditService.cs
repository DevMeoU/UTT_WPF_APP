using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SalesManagerApp.Data;
using SalesManagerApp.Models;

namespace SalesManagerApp.Services
{
    public class AuditService
    {
        private readonly AppDbContext _db;

        public AuditService(AppDbContext db)
        {
            _db = db;
        }

        public async Task LogAsync(string action, string entity, string entityId, string details, int? userId = null)
        {
            var log = new AuditLog
            {
                Action = action,
                Entity = entity,
                EntityId = entityId,
                Details = details,
                UserId = userId,
                Timestamp = DateTime.UtcNow
            };
            _db.AuditLogs.Add(log);
            await _db.SaveChangesAsync();
        }

        public async Task<System.Collections.Generic.List<AuditLog>> GetRecentAsync(int limit = 200)
        {
            return await _db.AuditLogs.OrderByDescending(a => a.Timestamp).Take(limit).ToListAsync();
        }
    }
}
