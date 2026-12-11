using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;
using ProductAPP.Dao;
using ProductAPP.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceProject.Tests
{
    internal class ProductDaoIntegrationTest
    {
        private ProductDao _productDao = null!;
        private string _connectionString = null!;
        private int _testProductId;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            // Read test database configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            _connectionString =
                configuration.GetConnectionString("EcommerceDb")!;

            // Create REAL DAO object
            _productDao = new ProductDao();

            // Ensure the database is reachable
            using var connection =
                new SqlConnection(_connectionString);

            connection.Open();
        }

        [SetUp]
        public void Setup()
        {
            // Generate a unique test Product ID
            _testProductId = Random.Shared.Next(100000, 999999);

            // Ensure the required category exists
            using var connection =
                new SqlConnection(_connectionString);

            connection.Open();

            using var command = new SqlCommand(
                @"IF NOT EXISTS
              (SELECT 1 FROM Categories WHERE Id = 1)
              INSERT INTO Categories
              (Id, CategoryName)
              VALUES (1, 'Electronics')",
                connection);

            command.ExecuteNonQuery();
        }

        // --------------------------------
        // 1. ADD PRODUCT
        // --------------------------------

        [Test]
        public void AddProduct_ValidProduct_ProductShouldBeInserted()
        {
            // Arrange
            var product = new Product
            {
                ProductId = _testProductId,
                ProductName = "Test Laptop",
                CategoryId = 1,
                Price = 50000
            };

            // Act
            int result = _productDao.AddProduct(product);

            // Assert
            Assert.That(result, Is.GreaterThan(0));

            // Verify directly in SQL Server
            using var connection =
                new SqlConnection(_connectionString);

            connection.Open();

            using var command = new SqlCommand(
                "SELECT COUNT(*) FROM Products WHERE ProductId = @Id",
                connection);

            command.Parameters.AddWithValue("@Id", _testProductId);

            int count = Convert.ToInt32(command.ExecuteScalar());

            Assert.That(count, Is.EqualTo(1));
        }

        // --------------------------------
        // 2. GET ALL PRODUCTS
        // --------------------------------

        [Test]
        public void GetAllProducts_ProductsExist_ReturnsProductList()
        {
            // Arrange
            var product = new Product
            {
                ProductId = _testProductId,
                ProductName = "Test Mouse",
                CategoryId = 1,
                Price = 800
            };

            _productDao.AddProduct(product);

            // Act
            List<Product> result = _productDao.GetAllProducts();

            // Assert
            Assert.That(result, Is.Not.Null);

            Assert.That(
                result.Exists(p => p.ProductId == _testProductId),
                Is.True);
        }

        // --------------------------------
        // 3. GET PRODUCT BY ID
        // --------------------------------

        [Test]
        public void GetProductById_ExistingId_ReturnsProduct()
        {
            // Arrange
            var product = new Product
            {
                ProductId = _testProductId,
                ProductName = "Test Keyboard",
                CategoryId = 1,
                Price = 1500
            };

            _productDao.AddProduct(product);

            // Act
            Product? result =
                _productDao.GetProductById(_testProductId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ProductId,
                Is.EqualTo(_testProductId));

            Assert.That(result.ProductName,
                Is.EqualTo("Test Keyboard"));
        }

        [Test]
        public void GetProductById_NonExistingId_ReturnsNull()
        {
            // Arrange
            int nonExistingId = 999999999;

            // Act
            Product? result =
                _productDao.GetProductById(nonExistingId);

            // Assert
            Assert.That(result, Is.Null);
        }

        // --------------------------------
        // CLEANUP
        // --------------------------------

        [TearDown]
        public void Cleanup()
        {
            using var connection =
                new SqlConnection(_connectionString);

            connection.Open();

            using var command = new SqlCommand(
                "DELETE FROM Products WHERE ProductId = @Id",
                connection);

            command.Parameters.AddWithValue("@Id", _testProductId);

            command.ExecuteNonQuery();
        }
    }
}
