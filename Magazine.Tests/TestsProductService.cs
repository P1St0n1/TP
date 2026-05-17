using Magazine.Core.Models;
using Magazine.Core.Services;
using Magazine.WebApi.Data;
using Magazine.WebApi.Services;
using Microsoft.Data.Sqlite;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace Magazine.Tests
{
    [TestFixture]
    [NonParallelizable] // ✅ Обязательно для shared in-memory DB
    public class TestsProductService
    {
        private IProductService _productService = null!;
        private SqliteConnection _connection = null!;

        [SetUp]
        public void Setup()
        {
            _connection = new SqliteConnection("Data Source=LabTestDb;Mode=Memory;Cache=Shared");
            _connection.Open();
            var dataBase = new DataBase(_connection.ConnectionString);
            _productService = new ProductService(dataBase);
        }

        [TearDown]
        public void TearDown() => _connection?.Close();

        [Test]
        public async Task AddAsync_ValidProduct_ReturnsProductWithId()
        {
            var product = new Product { Name = "Смартфон", Definition = "Флагманский", Price = 59999.99m, Image = "phone.jpg" };
            var result = await _productService.AddAsync(product);
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result.Id, Is.Not.EqualTo(Guid.Empty));
                Assert.That(result.Name, Is.EqualTo("Смартфон"));
            });
        }

        [Test]
        public void AddAsync_NullProduct_Throws() =>
            Assert.ThrowsAsync<ArgumentNullException>(async () => await _productService.AddAsync(null!));

        [Test]
        public void AddAsync_EmptyName_Throws() =>
            Assert.ThrowsAsync<ArgumentException>(async () => await _productService.AddAsync(new Product { Name = "", Price = 100 }));

        [Test]
        public void AddAsync_NegativePrice_Throws() =>
            Assert.ThrowsAsync<ArgumentException>(async () => await _productService.AddAsync(new Product { Name = "Test", Price = -1 }));

        [Test]
        public async Task RemoveAsync_ExistingId_ReturnsRemovedProduct()
        {
            var added = await _productService.AddAsync(new Product { Name = "Test", Price = 100 });
            var removed = await _productService.RemoveAsync(added.Id);
            Assert.That(removed.Id, Is.EqualTo(added.Id));
        }

        [Test]
        public void RemoveAsync_NonExistingId_Throws() =>
            Assert.ThrowsAsync<KeyNotFoundException>(async () => await _productService.RemoveAsync(Guid.NewGuid()));

        [Test]
        public async Task EditAsync_ValidProduct_ReturnsUpdated()
        {
            var p = await _productService.AddAsync(new Product { Name = "Test", Price = 100 });
            p.Price = 200; p.Definition = "Upd";
            var res = await _productService.EditAsync(p);
            Assert.That(res.Price, Is.EqualTo(200m));
        }

        [Test]
        public void EditAsync_NonExisting_Throws() =>
            Assert.ThrowsAsync<KeyNotFoundException>(async () => await _productService.EditAsync(new Product { Id = Guid.NewGuid(), Price = 100 }));

        [Test]
        public async Task SearchAsync_ById_ReturnsProduct()
        {
            var added = await _productService.AddAsync(new Product { Name = "X", Price = 50 });
            Assert.That((await _productService.SearchAsync(id: added.Id))!.Id, Is.EqualTo(added.Id));
        }

        [Test]
        public async Task SearchAsync_ByName_ReturnsProduct()
        {
            await _productService.AddAsync(new Product { Name = "UniqueName", Price = 50 });
            Assert.That(await _productService.SearchAsync(name: "UniqueName"), Is.Not.Null);
        }

        [Test]
        public async Task SearchAsync_NotFound_ReturnsNull() =>
            Assert.That(await _productService.SearchAsync(id: Guid.NewGuid()), Is.Null);
    }
}