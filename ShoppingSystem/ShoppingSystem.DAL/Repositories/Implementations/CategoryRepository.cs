using Microsoft.EntityFrameworkCore;
using ShoppingSystem.DAL.Data;
using ShoppingSystem.DAL.Entities;
using ShoppingSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.DAL.Repositories.Implementations
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Product>> GetProductsByCategoryIdAsync(int categoryId)
        {
            var category = await _context.Categories.FindAsync(categoryId);

            var products = await _context.ProductCategories
                .AsNoTracking()
                .Where(pc => pc.CategoryId == categoryId)
                .Select(pc => pc.Product)
                .ToListAsync();

            return products;
        }
    }
}
