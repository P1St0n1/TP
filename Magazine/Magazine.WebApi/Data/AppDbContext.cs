using Magazine.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Magazine.WebApi.Data
{
    public class AppDbContext : DbContext
    {
        //Контекст базы данных для работы с Entity Framework Core
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
        }
        public DbSet<Product> Products { get; set; } = null!; //Таблица товаров в базе данных
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Настройка сущности Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
                entity.Property(p => p.Definition).IsRequired().HasMaxLength(1000);
                entity.Property(p => p.Price).IsRequired().HasPrecision(18, 2);
                entity.Property(p => p.Image).HasMaxLength(500);
            });
        }

    }
}
