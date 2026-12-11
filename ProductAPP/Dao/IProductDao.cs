using ProductAPP.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductAPP.Dao
{
    public interface IProductDao
    {
        int AddProduct(Product product);

        List<Product> GetAllProducts();

        Product?GetProductById(int id);
    }
}
