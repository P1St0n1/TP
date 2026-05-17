using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Magazine.Core.Models
{
    // П.5: Явное указание индекса через атрибут (EF Core 5+)
    [Index(nameof(Id))]
    public class Product
    {
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Definition { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? Image { get; set; }

        // П.8: Новое поле для миграции
        public string? Category { get; set; }
    }
}