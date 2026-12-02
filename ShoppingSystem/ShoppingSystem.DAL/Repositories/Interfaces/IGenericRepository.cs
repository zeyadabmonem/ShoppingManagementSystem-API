using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.DAL.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T :class 
    {
        Task<T> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task<T> CreateAsync(T entity);
        void UpdateAsync(T entity);
        void DeleteAsync(T entity);
    }
}
