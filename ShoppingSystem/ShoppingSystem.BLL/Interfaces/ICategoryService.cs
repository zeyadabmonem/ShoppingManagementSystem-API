using ShoppingSystem.BLL.DTOs.Categories;
using ShoppingSystem.BLL.DTOs.Products;
using ShoppingSystem.DAL.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.BLL.Interfaces
{
    public interface ICategoryService
    {
        Task<CategoryResponseDTO> CreateAsync(CreateCategoryDTO dto);
        Task<List<CategoryResponseDTO>> GetAllAsync();
        Task<CategoryResponseDTO> GetByIdAsync(int id);
        Task<CategoryResponseDTO> UpdateAsync(int id, UpdateCategoryDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<List<ProductResponseDTO>> GetProductsAsync(int categoryId);
    }
}
