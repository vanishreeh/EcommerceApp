using Microsoft.Data.SqlClient;
using ProductAPP.Dao;
using ProductAPP.Exceptions;
using ProductAPP.Model;
using ProductAPP.Services;

namespace ProductAPP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IProductDao productdao=new ProductDao();
            IProductService service = new ProductService(productdao);
            try
            {
                Product? product = service.GetProductById(200);
                Console.WriteLine(product.ProductName);
                Console.WriteLine(product.CategoryId);
                Console.WriteLine(product.Price);
                Console.WriteLine("New line got added here");
            }
            catch (ProductNotFoundException pnex)
            {
                Console.WriteLine(pnex.Message);
            }
            
            //Console.WriteLine(product);
            //Product product1 = new Product()
            //{
            //    ProductId = 25,
            //    ProductName = "Laptop",
            //    CategoryId = 1,
            //    Price = 75000.98m
            //};

            //service.AddProduct(product1);

            //foreach(var product in service.GetAllProducts())
            //{
            //    Console.WriteLine(product);
            //}
            //    ProductServiceDisconn disconn= new ProductServiceDisconn();
            //    foreach (var product in disconn.GetAllProducts())
            //    {
            //        Console.WriteLine(product);
            //    }
            //}
        }
    }
}
