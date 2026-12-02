using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.BLL.DTOs.Categories
{
    public class CreateCategoryDTO
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
