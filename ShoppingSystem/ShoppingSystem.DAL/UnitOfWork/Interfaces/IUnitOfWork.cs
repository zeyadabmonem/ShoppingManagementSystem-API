using ShoppingSystem.DAL.Entities;
using ShoppingSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.DAL.UnitOfWork.Interfaces
{
    public interface IUnitOfWork
    {
        ICategoryRepository Categories { get; }
        IProductRepository Products { get; }
        //IGenericRepository<Category> Categories { get; }

        Task<int> SaveChangesAsync();
    }
}
