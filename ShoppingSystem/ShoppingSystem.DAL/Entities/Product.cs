using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.DAL.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        // Relations
        public ICollection<ProductCategory> ProductCategories { get; set; }
            = new List<ProductCategory>();

    }
}
