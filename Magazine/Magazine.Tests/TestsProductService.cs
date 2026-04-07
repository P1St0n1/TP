using Magazine.Core.Models;
using Magazine.Core.Services;
using Magazine.WebApi.Services;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Magazine.Tests
{
    [TestFixture]
    public class TestsProductService
    {
        private IProductService _productService;
        private string _testFilePath;
        private IConfiguration _configuration;

        [SetUp]
        public void Setup()
        {
            // Создаём временный файл для тестов
            _testFilePath = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestDatabase.txt");

            Console.WriteLine($"Путь к файлу базы данных: {_testFilePath}");
            Console.WriteLine($"Текущая директория тестов: {TestContext.CurrentContext.TestDirectory}");

            // Создаём конфигурацию
            _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "DatabaseFilePath", _testFilePath }
            })
            .Build();

            // Создаём сервис
            _productService = new ProductService(_configuration);
        }

        [TearDown]
        public void TearDown()
        {
            // Очищаем тестовый файл
            //if (File.Exists(_testFilePath))
            //{
              //  File.Delete(_testFilePath);
            //}
        }

        #region Тесты метода AddAsync

        [Test]
        public async Task AddAsync_ValidProduct_ReturnsProductWithId()
        {
            // Arrange
            var product = new Product
            {
                Name = "Смартфон",
                Definition = "Флагманский смартфон",
                Price = 59999.99m,
                Image = "phone.jpg"
            };

            // Act
            var result = await _productService.AddAsync(product);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(result.Name, Is.EqualTo("Смартфон"));
        }

        [Test]
        public void AddAsync_NullProduct_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.ThrowsAsync<ArgumentNullException>(
                async () => await _productService.AddAsync(null!)
            );
        }

        [Test]
        public void AddAsync_EmptyName_ThrowsArgumentException()
        {
            // Arrange
            var product = new Product
            {
                Name = "",
                Definition = "Test",
                Price = 100
            };

            // Act & Assert
            Assert.ThrowsAsync<ArgumentException>(
                async () => await _productService.AddAsync(product)
            );
        }

        [Test]
        public void AddAsync_NegativePrice_ThrowsArgumentException()
        {
            // Arrange
            var product = new Product
            {
                Name = "Test",
                Definition = "Test",
                Price = -100
            };

            // Act & Assert
            Assert.ThrowsAsync<ArgumentException>(
                async () => await _productService.AddAsync(product)
            );
        }

        #endregion

        #region Тесты метода RemoveAsync

        [Test]
        public async Task RemoveAsync_ExistingId_ReturnsRemovedProduct()
        {
            // Arrange
            var product = new Product
            {
                Name = "Смартфон",
                Definition = "Флагман",
                Price = 59999.99m
            };
            var addedProduct = await _productService.AddAsync(product);

            // Act
            var removedProduct = await _productService.RemoveAsync(addedProduct.Id);

            // Assert
            Assert.That(removedProduct, Is.Not.Null);
            Assert.That(removedProduct.Id, Is.EqualTo(addedProduct.Id));
        }

        [Test]
        public void RemoveAsync_NonExistingId_ThrowsKeyNotFoundException()
        {
            // Act & Assert
            Assert.ThrowsAsync<KeyNotFoundException>(
                async () => await _productService.RemoveAsync(Guid.NewGuid())
            );
        }

        #endregion

        #region Тесты метода EditAsync

        [Test]
        public async Task EditAsync_ValidProduct_ReturnsUpdatedProduct()
        {
            // Arrange
            var product = new Product
            {
                Name = "Смартфон",
                Definition = "Старое описание",
                Price = 59999.99m
            };
            var addedProduct = await _productService.AddAsync(product);

            // Изменяем продукт
            addedProduct.Definition = "Новое описание";
            addedProduct.Price = 69999.99m;

            // Act
            var updatedProduct = await _productService.EditAsync(addedProduct);

            // Assert
            Assert.That(updatedProduct.Definition, Is.EqualTo("Новое описание"));
            Assert.That(updatedProduct.Price, Is.EqualTo(69999.99m));
        }

        [Test]
        public void EditAsync_NonExistingProduct_ThrowsKeyNotFoundException()
        {
            // Arrange
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = "Test",
                Definition = "Test",
                Price = 100
            };

            // Act & Assert
            Assert.ThrowsAsync<KeyNotFoundException>(
                async () => await _productService.EditAsync(product)
            );
        }

        #endregion

        #region Тесты метода SearchAsync

        [Test]
        public async Task SearchAsync_ById_ReturnsProduct()
        {
            // Arrange
            var product = new Product
            {
                Name = "Смартфон",
                Definition = "Флагман",
                Price = 59999.99m
            };
            var addedProduct = await _productService.AddAsync(product);

            // Act
            var foundProduct = await _productService.SearchAsync(id: addedProduct.Id);

            // Assert
            Assert.That(foundProduct, Is.Not.Null);
            Assert.That(foundProduct.Id, Is.EqualTo(addedProduct.Id));
        }

        [Test]
        public async Task SearchAsync_ByName_ReturnsProduct()
        {
            // Arrange
            var product = new Product
            {
                Name = "Смартфон",
                Definition = "Флагман",
                Price = 59999.99m
            };
            await _productService.AddAsync(product);

            // Act
            var foundProduct = await _productService.SearchAsync(name: "Смартфон");

            // Assert
            Assert.That(foundProduct, Is.Not.Null);
            Assert.That(foundProduct.Name, Is.EqualTo("Смартфон"));
        }

        [Test]
        public async Task SearchAsync_NotFound_ReturnsNull()
        {
            // Act
            var result = await _productService.SearchAsync(id: Guid.NewGuid());

            // Assert
            Assert.That(result, Is.Null);
        }

        #endregion
    }
}