using Magazine.Core.Models;
using Magazine.Core.Services;
using Magazine.WebApi.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace Magazine.Tests
{
    [TestFixture]
    public class TestsProductController
    {
        private Mock<IProductService> _mockService;
        private ProductController _controller;

        [SetUp]
        public void Setup()
        {
            _mockService = new Mock<IProductService>();
            _controller = new ProductController(_mockService.Object);
        }

        #region Тесты метода Add

        [Test]
        public async Task Add_ValidProduct_ReturnsOkResult()
        {
            // Arrange
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = "Смартфон",
                Definition = "Флагман",
                Price = 59999.99m
            };

            _mockService.Setup(x => x.AddAsync(It.IsAny<Product>()))
                .ReturnsAsync(product);

            // Act
            var result = await _controller.Add(product);

            // Assert
            Assert.That(result, Is.Not.Null);
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.Value, Is.EqualTo(product));
        }

        [Test]
        public async Task Add_InvalidProduct_ReturnsBadRequest()
        {
            // Arrange
            var product = new Product
            {
                Name = "",
                Definition = "Test",
                Price = 100
            };

            _mockService.Setup(x => x.AddAsync(It.IsAny<Product>()))
                .ThrowsAsync(new ArgumentException("Название товара не может быть пустым"));

            // Act
            var result = await _controller.Add(product);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
        }

        #endregion

        #region Тесты метода Remove

        [Test]
        public async Task Remove_ExistingId_ReturnsOkResult()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var product = new Product
            {
                Id = productId,
                Name = "Смартфон",
                Definition = "Флагман",
                Price = 59999.99m
            };

            _mockService.Setup(x => x.RemoveAsync(productId))
                .ReturnsAsync(product);

            // Act
            var result = await _controller.Remove(productId);

            // Assert
            Assert.That(result, Is.Not.Null);
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.Value, Is.EqualTo(product));
        }

        [Test]
        public async Task Remove_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            var productId = Guid.NewGuid();

            _mockService.Setup(x => x.RemoveAsync(productId))
                .ThrowsAsync(new KeyNotFoundException($"Товар с Id {productId} не найден"));

            // Act
            var result = await _controller.Remove(productId);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
        }

        #endregion

        #region Тесты метода Edit

        [Test]
        public async Task Edit_ValidProduct_ReturnsOkResult()
        {
            // Arrange
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = "Смартфон",
                Definition = "Обновлённое описание",
                Price = 69999.99m
            };

            _mockService.Setup(x => x.EditAsync(It.IsAny<Product>()))
                .ReturnsAsync(product);

            // Act
            var result = await _controller.Edit(product);

            // Assert
            Assert.That(result, Is.Not.Null);
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.Value, Is.EqualTo(product));
        }

        [Test]
        public async Task Edit_NonExistingProduct_ReturnsNotFound()
        {
            // Arrange
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = "Test",
                Definition = "Test",
                Price = 100
            };

            _mockService.Setup(x => x.EditAsync(It.IsAny<Product>()))
                .ThrowsAsync(new KeyNotFoundException($"Товар с Id {product.Id} не найден"));

            // Act
            var result = await _controller.Edit(product);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
        }

        #endregion

        #region Тесты метода GetById

        [Test]
        public async Task GetById_ExistingId_ReturnsOkResult()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var product = new Product
            {
                Id = productId,
                Name = "Смартфон",
                Definition = "Флагман",
                Price = 59999.99m
            };

            _mockService.Setup(x => x.SearchAsync(id: productId, name: null))
                .ReturnsAsync(product);

            // Act
            var result = await _controller.GetById(productId);

            // Assert
            Assert.That(result, Is.Not.Null);
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.Value, Is.EqualTo(product));
        }

        [Test]
        public async Task GetById_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            var productId = Guid.NewGuid();

            _mockService.Setup(x => x.SearchAsync(id: productId, name: null))
                .ReturnsAsync((Product?)null);

            // Act
            var result = await _controller.GetById(productId);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
        }

        #endregion

        #region Тесты метода GetByName

        [Test]
        public async Task GetByName_ExistingName_ReturnsOkResult()
        {
            // Arrange
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = "Смартфон",
                Definition = "Флагман",
                Price = 59999.99m
            };

            _mockService.Setup(x => x.SearchAsync(id: null, name: "Смартфон"))
                .ReturnsAsync(product);

            // Act
            var result = await _controller.GetByName("Смартфон");

            // Assert
            Assert.That(result, Is.Not.Null);
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.Value, Is.EqualTo(product));
        }

        [Test]
        public async Task GetByName_NonExistingName_ReturnsNotFound()
        {
            // Arrange
            _mockService.Setup(x => x.SearchAsync(id: null, name: "Несуществующий"))
                .ReturnsAsync((Product?)null);

            // Act
            var result = await _controller.GetByName("Несуществующий");

            // Assert
            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
        }

        #endregion
    }
}