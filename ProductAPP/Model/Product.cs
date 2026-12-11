using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ProductAPP.Model
{
    public class Product
    {
        int _productId;
        
        public int ProductId { get; set; }

        public string? ProductName { get; set; }

        public int? CategoryId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Price { get; set; }

        [ForeignKey(nameof(CategoryId))]
        //Navigarion Property
        public Category? Category { get; set; }


        public override string ToString()
        {
           return  $"Id::{ProductId}\tName::{ProductName}\tPrice::{Price}\tCategoryId::{CategoryId}";
        }
    }
}
