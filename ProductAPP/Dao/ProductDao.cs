using Microsoft.Data.SqlClient;
using ProductAPP.Model;
using ProductAPP.Util;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using System.Data;

namespace ProductAPP.Dao
{
    public class ProductDao : IProductDao
    {

   

        public int AddProduct(Product product)
        {
            
            string query = """
                   Insert into Products(ProductId,ProductName,CategoryId,Price)
                   Values(@ProductId,@ProductName,@categoryId,@Price)
                """;
            SqlConnection connection = DbConn.GetConnection();
            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ProductId", product.ProductId);
            command.Parameters.AddWithValue("@ProductName", product.ProductName);
            command.Parameters.AddWithValue("@CategoryId", product.CategoryId);
            command.Parameters.AddWithValue("@Price", product.Price);

            connection.Open();
            int addProductStatus = command.ExecuteNonQuery();
            return addProductStatus;
        }

        public List<Product> GetAllProducts()
        {
            List<Product>products= new List<Product>();
           using SqlConnection connection =DbConn.GetConnection();
            string query = "select * from Products";
            using SqlCommand command = new SqlCommand(query, connection);
            //open database connection
            connection.Open();
            //Read data
            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                Product product = new Product();
                product.ProductId = (int)reader["ProductId"];
                product.ProductName = (string)reader["ProductName"];
                product.Price = (decimal)reader["Price"];
                product.CategoryId = reader["CategoryId"] == DBNull.Value ? 0 : (int)reader["CategoryId"];

                products.Add(product);

            }             

            return products;
        }
        public Product? GetProductById(int id)
        {
            Product? product = null;
            using SqlConnection connection = DbConn.GetConnection();
            using SqlCommand command = new SqlCommand("spGetProductById", connection);
            command.CommandType=CommandType.StoredProcedure;
            //input parameter
            command.Parameters.AddWithValue("@productId", id);
            connection.Open();
            using SqlDataReader reader=command.ExecuteReader();
            if (reader.Read())
            {
                Product product1 = new Product();
                product1.ProductId = (int)reader["ProductId"];
                product1.ProductName = (string)reader["ProductName"];
                product1.Price = (decimal)reader["Price"];
                product1.CategoryId = reader["CategoryId"] == DBNull.Value ? 0 : (int)reader["CategoryId"];
                return product1;

            }
            return null;
            
           



        }
    }
}
