using ShoppingSystem.DAL.Entities;
using ShoppingSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.DAL.Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        public Task<List<Product>> GetLowStockProductsAsync(int threshold)
        {
            throw new NotImplementedException();
        }
    }
}
