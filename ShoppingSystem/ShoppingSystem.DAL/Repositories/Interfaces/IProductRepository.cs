using ShoppingSystem.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.DAL.Repositories.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<List<Product>> GetLowStockProductsAsync(int threshold);
        
        // Coming specific business logic methods needed

        // GetMostExpensiveProductsAsync()
        // GetProductsByCategoryAsync()
        // GetOutOfStockProductsAsync()
    }
}
