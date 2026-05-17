using Magazine.Core.Models;
using Magazine.Core.Services;
using Magazine.WebApi.Data;
using Microsoft.EntityFrameworkCore;

namespace Magazine.WebApi.Services
{
    public class DataBaseProductService : IProductService
    {
        private readonly ApplicationContext _context;

        public DataBaseProductService(ApplicationContext context) => _context = context;

        public async Task<Product> AddAsync(Product product)
        {
            if (product == null) throw new ArgumentNullException(nameof(product));
            if (string.IsNullOrWhiteSpace(product.Name)) throw new ArgumentException("Название не может быть пустым", nameof(product.Name));
            if (product.Price < 0) throw new ArgumentException("Цена не может быть отрицательной", nameof(product.Price));

            if (product.Id == Guid.Empty) product.Id = Guid.NewGuid();
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<Product?> SearchAsync(Guid? id = null, string? name = null)
        {
            if (id.HasValue) return await _context.Products.FindAsync(id.Value);
            if (!string.IsNullOrWhiteSpace(name)) return await _context.Products.FirstOrDefaultAsync(p => p.Name == name);
            return null;
        }

        public async Task<Product> RemoveAsync(Guid id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) throw new KeyNotFoundException($"Товар с Id {id} не найден");
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<Product> EditAsync(Product product)
        {
            if (product == null) throw new ArgumentNullException(nameof(product));
            var existing = await _context.Products.FindAsync(product.Id);
            if (existing == null) throw new KeyNotFoundException($"Товар с Id {product.Id} не найден");

            // Обновляем только изменённые поля
            _context.Entry(existing).CurrentValues.SetValues(product);
            await _context.SaveChangesAsync();
            return product;
        }
    }
}