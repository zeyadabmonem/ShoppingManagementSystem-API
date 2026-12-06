using ShoppingSystem.DAL.Entities;
using ShoppingSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.DAL.Repositories.Interfaces
{
    public interface ICategoryRepository :IGenericRepository<Category>
    {
        Task<List<Product>> GetProductsByCategoryIdAsync(int categoryId);
    }
}
