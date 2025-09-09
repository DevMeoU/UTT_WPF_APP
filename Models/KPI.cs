using System;
using System.ComponentModel.DataAnnotations;

namespace SalesManagerApp.Models
{
    public class KPI
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        public decimal Target { get; set; }
        public decimal CurrentValue { get; set; }
        public decimal Threshold { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
