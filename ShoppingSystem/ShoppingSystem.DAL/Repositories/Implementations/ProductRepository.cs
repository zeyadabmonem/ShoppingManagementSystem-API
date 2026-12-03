using Microsoft.EntityFrameworkCore;
using ShoppingSystem.DAL.Data;
using ShoppingSystem.DAL.Entities;
using ShoppingSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ShoppingSystem.DAL.Repositories.Implementations
{
    public class ProductRepository : GenericRepository<Product> ,IProductRepository 
    {
        public ProductRepository(AppDbContext context) :base(context)
        {
        }
        public async Task<List<Product>> GetLowStockProductsAsync(int threshold)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(p => p.Quantity <= threshold)
                .OrderBy(p => p.Quantity)
                .ToListAsync();
        }
    }
}
