using ProductAPP.Dao;
using ProductAPP.Exceptions;
using ProductAPP.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductAPP.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductDao _productDao;
        public ProductService(IProductDao productDao)
        {
            _productDao = productDao;
        }
        //IProductDao _productDao = new ProductDao();
    
        public int AddProduct(Product product)
        {
            // Business validation 
            ValidateProduct(product);

            try
            {
                return _productDao.AddProduct(product);
            }
            catch (DataAccessException ex)
            {
                throw new ProductException(
                    "Unable to add product.", ex);
            }
        }

        public List<Product> GetAllProducts()
        {
            return _productDao.GetAllProducts();
        }

        public Product? GetProductById(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException(
                    "Product ID must be greater than zero.");
            }

            Product? product = _productDao.GetProductById(id);

            if (product == null)
            {
                throw new ProductNotFoundException(
                    $"Product with ID {id} was not found.");
            }

            return product;
        }
        private static void ValidateProduct(Product product)
        {
            if (product == null)
            {
                throw new ProductException(
                    "Product details are required.");
            }

            if (product.ProductId <= 0)
            {
                throw new ProductException(
                    "Product ID must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(product.ProductName))
            {
                throw new ProductException(
                    "Product name is required.");
            }

            if (product.ProductName.Length > 200)
            {
                throw new ProductException(
                    "Product name cannot exceed 200 characters.");
            }

            if (product.CategoryId == null ||
                product.CategoryId <= 0)
            {
                throw new ProductException(
                    "Valid category ID is required.");
            }

            if (product.Price == null ||
                product.Price <= 0)
            {
                throw new ProductException(
                    "Product price must be greater than zero.");
            }
        }
    }
}
