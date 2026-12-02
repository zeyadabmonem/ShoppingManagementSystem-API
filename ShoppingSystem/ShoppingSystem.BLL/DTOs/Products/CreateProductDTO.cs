using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.BLL.DTOs.Products
{
    public class CreateProductDTO
    {
        public string Name { get; set; }
        public string SKU { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
