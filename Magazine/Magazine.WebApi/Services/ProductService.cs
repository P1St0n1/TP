using Magazine.Core.Models;
using Magazine.Core.Services;
using Magazine.WebApi.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Magazine.WebApi.Services
{
    public class ProductService : IProductService //Реализация сервиса для работы с товарами
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context; 
        }

        public async Task<Product> AddAsync(Product product) //Добавляет новый товар в базу данных
        {
            if (product == null) 
                throw new ArgumentNullException(nameof(product));

            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("Название товара не может быть пустым", nameof(product.Name));

            if (product.Price < 0)
                throw new ArgumentException("Цена не может быть отрицательной", nameof(product.Price));

            if (product.Id == Guid.Empty) 
            {
                product.Id = Guid.NewGuid(); //Генерируем новый Id, если не указан
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return product;
        }

        public async Task<Product> RemoveAsync(Guid id) //Удаляет товар из базы данных
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                throw new KeyNotFoundException($"Товар с Id {id} не найден");

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return product;
        }

        public async Task<Product> EditAsync(Product product) //Изменяет существующий товар
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            var existingProduct = await _context.Products.FindAsync(product.Id);

            if (existingProduct == null)
                throw new KeyNotFoundException($"Товар с Id {product.Id} не найден");

            //Обновляем свойства
            existingProduct.Name = product.Name;
            existingProduct.Definition = product.Definition;
            existingProduct.Price = product.Price;
            existingProduct.Image = product.Image;

            _context.Products.Update(existingProduct);
            await _context.SaveChangesAsync();

            return existingProduct;
        }

        public async Task<Product?> SearchAsync(Guid? id = null, string? name = null) //Ищет товар по параметрам
        {
            if (id.HasValue)
            {
                return await _context.Products.FindAsync(id.Value);
            }

            if (!string.IsNullOrWhiteSpace(name))
            {
                return await _context.Products.FirstOrDefaultAsync(p => p.Name.ToLower() == name.ToLower());
            }

            return null;
        }
    }
}
