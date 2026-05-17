using Magazine.Core.Models;
using Magazine.Core.Services;
using Magazine.WebApi.Data;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Magazine.WebApi.Services
{
    /// <summary>
    /// Реализация сервиса для работы с товарами через SQLite
    /// </summary>
    public class ProductService : IProductService
    {
        private readonly DataBase _dataBase;

        public ProductService(DataBase dataBase)
        {
            _dataBase = dataBase;
        }

        /// <summary>
        /// Добавляет новый товар
        /// </summary>
        public async Task<Product> AddAsync(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("Название товара не может быть пустым", nameof(product.Name));

            if (product.Price < 0)
                throw new ArgumentException("Цена не может быть отрицательной", nameof(product.Price));

            // Генерируем новый Id, если не указан
            if (product.Id == Guid.Empty)
            {
                product.Id = Guid.NewGuid();
            }

            await _dataBase.InsertAsync(product);
            return product;
        }

        /// <summary>
        /// Удаляет товар по Id
        /// </summary>
        public async Task<Product> RemoveAsync(Guid id)
        {
            var product = await _dataBase.GetByIdAsync(id);

            if (product == null)
                throw new KeyNotFoundException($"Товар с Id {id} не найден");

            await _dataBase.DeleteAsync(id);
            return product;
        }

        /// <summary>
        /// Изменяет существующий товар
        /// </summary>
        public async Task<Product> EditAsync(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            var existingProduct = await _dataBase.GetByIdAsync(product.Id);

            if (existingProduct == null)
                throw new KeyNotFoundException($"Товар с Id {product.Id} не найден");

            await _dataBase.UpdateAsync(product);
            return product;
        }

        /// <summary>
        /// Ищет товар по параметрам
        /// </summary>
        public async Task<Product?> SearchAsync(Guid? id = null, string? name = null)
        {
            if (id.HasValue)
            {
                return await _dataBase.GetByIdAsync(id.Value);
            }

            if (!string.IsNullOrWhiteSpace(name))
            {
                return await _dataBase.GetByNameAsync(name);
            }

            return null;
        }
    }
}