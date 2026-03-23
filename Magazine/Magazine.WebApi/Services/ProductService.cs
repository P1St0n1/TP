using Magazine.Core.Models;
using Magazine.Core.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace Magazine.WebApi.Services
{
 
    /// Реализация сервиса для работы с товарами через файловую систему
 
    public class ProductService : IProductService
    {
        private readonly IConfiguration _configuration;
        private readonly string _filePath;
        private readonly Dictionary<Guid, Product> _products = new();
        private readonly Mutex _mutex = new(false, "ProductServiceMutex");

        public ProductService(IConfiguration configuration)
        {
            _configuration = configuration;
            _filePath = _configuration["DatabaseFilePath"] ?? "database.txt";
            InitFromFile();
        }

     
        /// Инициализирует данные из файла при запуске
     
        private void InitFromFile()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    var json = File.ReadAllText(_filePath);
                    var productsList = JsonSerializer.Deserialize<List<Product>>(json);

                    if (productsList != null)
                    {
                        foreach (var product in productsList)
                        {
                            _products[product.Id] = product;
                        }
                        Console.WriteLine($"Загружено {_products.Count} товаров из файла {_filePath}");
                    }
                }
                else
                {
                    Console.WriteLine($"Файл {_filePath} не найден, создаётся новый");
                    WriteToFile();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке данных: {ex.Message}");
                _products.Clear();
            }
        }

     
        /// Сохраняет данные в файл
     
        private void WriteToFile()
        {
            _mutex.WaitOne(); // Блокируем доступ для других потоков
            try
            {
                var productsList = new List<Product>(_products.Values);
                var json = JsonSerializer.Serialize(productsList, new JsonSerializerOptions
                {
                    WriteIndented = true // Красивое форматирование JSON
                });

                File.WriteAllText(_filePath, json);
                Console.WriteLine($"Данные сохранены в файл {_filePath}");
            }
            finally
            {
                _mutex.ReleaseMutex(); // Освобождаем блокировку
            }
        }

     
        /// Добавляет новый товар
     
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

            _products[product.Id] = product;
            WriteToFile(); // Сохраняем на диск

            return await Task.FromResult(product);
        }

     
        /// Удаляет товар по Id
     
        public async Task<Product> RemoveAsync(Guid id)
        {
            if (!_products.ContainsKey(id))
                throw new KeyNotFoundException($"Товар с Id {id} не найден");

            var product = _products[id];
            _products.Remove(id);
            WriteToFile(); // Сохраняем на диск

            return await Task.FromResult(product);
        }

     
        /// Изменяет существующий товар
     
        public async Task<Product> EditAsync(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (!_products.ContainsKey(product.Id))
                throw new KeyNotFoundException($"Товар с Id {product.Id} не найден");

            _products[product.Id] = product;
            WriteToFile(); // Сохраняем на диск

            return await Task.FromResult(product);
        }

     
        /// Ищет товар по параметрам
     
        public async Task<Product?> SearchAsync(Guid? id = null, string? name = null)
        {
            if (id.HasValue && _products.ContainsKey(id.Value))
            {
                return await Task.FromResult<Product?>(_products[id.Value]);
            }

            if (!string.IsNullOrWhiteSpace(name))
            {
                foreach (var product in _products.Values)
                {
                    if (product.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    {
                        return await Task.FromResult<Product?>(product);
                    }
                }
            }

            return await Task.FromResult<Product?>(null);
        }
    }
}