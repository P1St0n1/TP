using Magazine.Core.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Magazine.WebApi.Data
{
    public class DataBase
    {
        private readonly string _connectionString;

        private const string CREATE_TABLE = @"
            CREATE TABLE IF NOT EXISTS Products (
                Id TEXT PRIMARY KEY NOT NULL,
                Name TEXT NOT NULL,
                Definition TEXT NOT NULL,
                Price REAL NOT NULL,
                Image TEXT
            )";

        private const string CREATE_INDEX = "CREATE INDEX IF NOT EXISTS idx_products_id ON Products(Id)";
        private const string SELECT_ALL = "SELECT * FROM Products";
        private const string SELECT_BY_ID = "SELECT * FROM Products WHERE Id = @Id";
        private const string SELECT_BY_NAME = "SELECT * FROM Products WHERE Name = @Name";
        private const string INSERT = @"
            INSERT INTO Products (Id, Name, Definition, Price, Image)
            VALUES (@Id, @Name, @Definition, @Price, @Image)";
        private const string UPDATE = @"
            UPDATE Products
            SET Name = @Name, Definition = @Definition, Price = @Price, Image = @Image
            WHERE Id = @Id";
        private const string DELETE = "DELETE FROM Products WHERE Id = @Id";

        public DataBase(string connectionString)
        {
            _connectionString = connectionString;
            Initialize();
        }

        public void Initialize()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var cmdTable = new SqliteCommand(CREATE_TABLE, connection);
            cmdTable.ExecuteNonQuery();
            using var cmdIndex = new SqliteCommand(CREATE_INDEX, connection);
            cmdIndex.ExecuteNonQuery();
        }

        public async Task<List<Product>> GetAllAsync()
        {
            var products = new List<Product>();
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();
            using var command = new SqliteCommand(SELECT_ALL, connection);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                products.Add(MapReaderToProduct(reader));
            return products;
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();
            using var command = new SqliteCommand(SELECT_BY_ID, connection);
            command.Parameters.AddWithValue("@Id", id.ToString());
            using var reader = await command.ExecuteReaderAsync();
            return await reader.ReadAsync() ? MapReaderToProduct(reader) : null;
        }

        public async Task<Product?> GetByNameAsync(string name)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();
            using var command = new SqliteCommand(SELECT_BY_NAME, connection);
            command.Parameters.AddWithValue("@Name", name);
            using var reader = await command.ExecuteReaderAsync();
            return await reader.ReadAsync() ? MapReaderToProduct(reader) : null;
        }

        public async Task<int> InsertAsync(Product product)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();
            using var command = new SqliteCommand(INSERT, connection);
            command.Parameters.AddWithValue("@Id", product.Id.ToString());
            command.Parameters.AddWithValue("@Name", product.Name);
            command.Parameters.AddWithValue("@Definition", product.Definition);
            command.Parameters.AddWithValue("@Price", product.Price); // Убрано .ToString()
            command.Parameters.AddWithValue("@Image", (object?)product.Image ?? DBNull.Value);
            return await command.ExecuteNonQueryAsync();
        }

        public async Task<int> UpdateAsync(Product product)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();
            using var command = new SqliteCommand(UPDATE, connection);
            command.Parameters.AddWithValue("@Id", product.Id.ToString());
            command.Parameters.AddWithValue("@Name", product.Name);
            command.Parameters.AddWithValue("@Definition", product.Definition);
            command.Parameters.AddWithValue("@Price", product.Price); // Убрано .ToString()
            command.Parameters.AddWithValue("@Image", (object?)product.Image ?? DBNull.Value);
            return await command.ExecuteNonQueryAsync();
        }

        public async Task<int> DeleteAsync(Guid id)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();
            using var command = new SqliteCommand(DELETE, connection);
            command.Parameters.AddWithValue("@Id", id.ToString());
            return await command.ExecuteNonQueryAsync();
        }

        private static Product MapReaderToProduct(SqliteDataReader reader) => new()
        {
            Id = Guid.Parse(reader.GetString(0)),
            Name = reader.GetString(1),
            Definition = reader.GetString(2),
            Price = reader.GetDecimal(3), // ✅ Исправлено: безопасное чтение REAL
            Image = reader.IsDBNull(4) ? null : reader.GetString(4)
        };
    }
}