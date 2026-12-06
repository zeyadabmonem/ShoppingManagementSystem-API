using ShoppingSystem.DAL.Data;
using ShoppingSystem.DAL.Entities;
using ShoppingSystem.DAL.Repositories.Implementations;
using ShoppingSystem.DAL.Repositories.Interfaces;
using ShoppingSystem.DAL.UnitOfWork.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.DAL.UnitOfWork.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        //private IGenericRepository<Category>? _categories;
        private readonly AppDbContext _context;
        private IProductRepository? _products;
        private ICategoryRepository? _categories;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        //public IGenericRepository<Category> Categories => _categories ??= new GenericRepository<Category>(_context);
        //public IGenericRepository<Product> Products => _products ??= new GenericRepository<Product>(_context);
        public IProductRepository Products => _products ??= new ProductRepository(_context);
        public ICategoryRepository Categories => _categories ??= new CategoryRepository(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
