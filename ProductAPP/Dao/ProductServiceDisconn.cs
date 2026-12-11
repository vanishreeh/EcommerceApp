//using Microsoft.Data.SqlClient;
//using ProductAPP.Model;
//using ProductAPP.Util;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Text;

//namespace ProductAPP.Dao
//{
//    internal class ProductServiceDisconn:IProductService
//    {
//        public int AddProduct(Product product)
//        {

//            return 1;
//        }


//        public List<Product> GetAllProducts()
//        {
//            List<Product> products = new List<Product>();
//            using SqlConnection connection = DbConn.GetConnection();
//            string query = "select * from Products";
//           using SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
//            //stores this in memory
//            DataSet dataset = new DataSet();
//            adapter.Fill(dataset,"Products");

//            DataTable datable = dataset.Tables["Products"];
//            //Read from the immeory table
//            foreach (DataRow row in datable.Rows) 
//            {
                    
//                Product product = new Product();
//                product.ProductId = (int)row["ProductId"];
//                product.ProductName = (string)row["ProductName"];
//                product.Price = (decimal)row["Price"];
//                product.CategoryId = row["CategoryId"] == DBNull.Value ? 0 : (int)row["CategoryId"];

//                products.Add(product);

//            }

//            return products;
//        }
//    }
//}
