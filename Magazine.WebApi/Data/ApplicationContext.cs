using Magazine.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Magazine.WebApi.Data
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
    }
}