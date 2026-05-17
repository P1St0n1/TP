using Magazine.Core.Models;
using Magazine.WebApi.Data;
using Microsoft.Data.Sqlite;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace Magazine.Tests
{
    [TestFixture]
    [NonParallelizable] // ✅ Важно для in-memory БД
    public class TestsDataBase
    {
        private SqliteConnection _connection = null!;
        private DataBase _dataBase = null!;

        [SetUp]
        public void Setup()
        {
            // ✅ Именованная in-memory БД с общим кэшем
            _connection = new SqliteConnection("Data Source=LabTestDb;Mode=Memory;Cache=Shared");
            _connection.Open();
            _dataBase = new DataBase(_connection.ConnectionString);
        }

        [TearDown]
        public void TearDown() => _connection?.Close();

        [Test]
        public void Initialize_CreatesTableAndIndex_Success()
        {
            using var command = new SqliteCommand(
                "SELECT name FROM sqlite_master WHERE type='table' AND name='Products'", _connection);
            var result = command.ExecuteScalar();
            Assert.That(result, Is.Not.Null.And.EqualTo("Products"));
        }

        [Test]
        public async Task InsertAsync_ValidProduct_ReturnsOneRowAffected()
        {
            var product = new Product { Id = Guid.NewGuid(), Name = "Смартфон", Definition = "Флагман", Price = 59999.99m, Image = "phone.jpg" };
            Assert.That(await _dataBase.InsertAsync(product), Is.EqualTo(1));
        }

        [Test]
        public async Task InsertAsync_NullImage_HandlesCorrectly()
        {
            var product = new Product { Id = Guid.NewGuid(), Name = "Ноутбук", Definition = "Игровой", Price = 150000m, Image = null };
            Assert.That(await _dataBase.InsertAsync(product), Is.EqualTo(1));
        }

        [Test]
        public async Task GetByIdAsync_ExistingId_ReturnsProduct()
        {
            var product = new Product { Id = Guid.NewGuid(), Name = "Смартфон", Definition = "Флагман", Price = 59999.99m };
            await _dataBase.InsertAsync(product);
            var found = await _dataBase.GetByIdAsync(product.Id);
            Assert.Multiple(() =>
            {
                Assert.That(found, Is.Not.Null);
                Assert.That(found.Id, Is.EqualTo(product.Id));
                Assert.That(found.Name, Is.EqualTo("Смартфон"));
            });
        }

        [Test]
        public async Task GetByIdAsync_NonExistingId_ReturnsNull() =>
            Assert.That(await _dataBase.GetByIdAsync(Guid.NewGuid()), Is.Null);

        [Test]
        public async Task GetByNameAsync_ExistingName_ReturnsProduct()
        {
            await _dataBase.InsertAsync(new Product { Id = Guid.NewGuid(), Name = "Смартфон", Definition = "Флагман", Price = 59999.99m });
            var found = await _dataBase.GetByNameAsync("Смартфон");
            Assert.That(found, Is.Not.Null.And.Property("Name").EqualTo("Смартфон"));
        }

        [Test]
        public async Task GetAllAsync_WithProducts_ReturnsAllProducts()
        {
            await _dataBase.InsertAsync(new Product { Id = Guid.NewGuid(), Name = "A", Definition = "D", Price = 10 });
            await _dataBase.InsertAsync(new Product { Id = Guid.NewGuid(), Name = "B", Definition = "D", Price = 20 });
            Assert.That((await _dataBase.GetAllAsync()).Count, Is.EqualTo(2));
        }

        [Test]
        public async Task UpdateAsync_ValidProduct_ReturnsOneRowAffected()
        {
            var product = new Product { Id = Guid.NewGuid(), Name = "Тест", Definition = "Старое", Price = 100 };
            await _dataBase.InsertAsync(product);
            product.Definition = "Новое"; product.Price = 200;
            Assert.That(await _dataBase.UpdateAsync(product), Is.EqualTo(1));
            var updated = await _dataBase.GetByIdAsync(product.Id);
            Assert.Multiple(() =>
            {
                Assert.That(updated.Definition, Is.EqualTo("Новое"));
                Assert.That(updated.Price, Is.EqualTo(200m));
            });
        }

        [Test]
        public async Task UpdateAsync_NonExistingProduct_ReturnsZeroRowsAffected() =>
            Assert.That(await _dataBase.UpdateAsync(new Product { Id = Guid.NewGuid(), Name = "X", Definition = "X", Price = 100 }), Is.EqualTo(0));

        [Test]
        public async Task DeleteAsync_ExistingId_ReturnsOneRowAffected()
        {
            var product = new Product { Id = Guid.NewGuid(), Name = "Тест", Definition = "Тест", Price = 100 };
            await _dataBase.InsertAsync(product);
            Assert.That(await _dataBase.DeleteAsync(product.Id), Is.EqualTo(1));
            Assert.That(await _dataBase.GetByIdAsync(product.Id), Is.Null);
        }

        [Test]
        public async Task DeleteAsync_NonExistingId_ReturnsZeroRowsAffected() =>
            Assert.That(await _dataBase.DeleteAsync(Guid.NewGuid()), Is.EqualTo(0));
    }
}