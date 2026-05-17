using Magazine.Core.Models;
using Magazine.Core.Services;
using Magazine.WebApi.Data;
using Magazine.WebApi.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace Magazine.Tests
{
    [TestFixture]
    [NonParallelizable] // Обязательно для shared in-memory БД
    public class TestsProductService
    {
        private IProductService _productService;
        private SqliteConnection _connection;

        [SetUp]
        public void Setup()
        {
            _connection = new SqliteConnection("Data Source=LabTestDbEF;Mode=Memory;Cache=Shared");
            _connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationContext>()
                .UseSqlite(_connection.ConnectionString)
                .Options;

            var context = new ApplicationContext(options);
            context.Database.EnsureCreated();

            _productService = new DataBaseProductService(context);
        }

        [TearDown]
        public void TearDown() => _connection?.Close();

        [Test]
        public async Task AddAsync_ValidProduct_ReturnsProductWithId()
        {
            var p = new Product { Name = "Смартфон", Definition = "Флагман", Price = 59999.99m };
            var res = await _productService.AddAsync(p);
            Assert.Multiple(() => { Assert.That(res, Is.Not.Null); Assert.That(res.Id, Is.Not.EqualTo(Guid.Empty)); });
        }
        [Test] public void AddAsync_NullProduct_Throws() => Assert.ThrowsAsync<ArgumentNullException>(async () => await _productService.AddAsync(null!));
        [Test] public void AddAsync_EmptyName_Throws() => Assert.ThrowsAsync<ArgumentException>(async () => await _productService.AddAsync(new Product { Name = "", Price = 100 }));
        [Test] public void AddAsync_NegativePrice_Throws() => Assert.ThrowsAsync<ArgumentException>(async () => await _productService.AddAsync(new Product { Name = "Test", Price = -1 }));

        [Test]
        public async Task RemoveAsync_ExistingId_ReturnsRemovedProduct()
        {
            var added = await _productService.AddAsync(new Product { Name = "Test", Price = 100 });
            Assert.That((await _productService.RemoveAsync(added.Id)).Id, Is.EqualTo(added.Id));
        }
        [Test] public void RemoveAsync_NonExistingId_Throws() => Assert.ThrowsAsync<KeyNotFoundException>(async () => await _productService.RemoveAsync(Guid.NewGuid()));

        [Test]
        public async Task EditAsync_ValidProduct_ReturnsUpdated()
        {
            var p = await _productService.AddAsync(new Product { Name = "Test", Price = 100 });
            p.Price = 200; p.Definition = "Upd";
            Assert.That((await _productService.EditAsync(p)).Price, Is.EqualTo(200m));
        }
        [Test] public void EditAsync_NonExisting_Throws() => Assert.ThrowsAsync<KeyNotFoundException>(async () => await _productService.EditAsync(new Product { Id = Guid.NewGuid(), Price = 100 }));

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
        [Test] public async Task SearchAsync_NotFound_ReturnsNull() => Assert.That(await _productService.SearchAsync(id: Guid.NewGuid()), Is.Null);
    }
}