using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.BLL.DTOs.Products
{
    public class CreateProductDTO
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string SKU { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
