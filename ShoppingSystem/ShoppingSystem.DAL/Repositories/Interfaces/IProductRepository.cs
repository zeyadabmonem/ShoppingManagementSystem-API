using ShoppingSystem.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.DAL.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetLowStockProductsAsync(int threshold);
    }
}
