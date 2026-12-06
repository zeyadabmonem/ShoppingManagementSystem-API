using ShoppingSystem.BLL.DTOs.Categories;
using ShoppingSystem.BLL.DTOs.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.BLL.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductResponseDTO>> GetAllAsync();
        Task<ProductResponseDTO> GetByIdAsync(int id);
        Task<ProductResponseDTO> CreateAsync(CreateProductDTO dTO);
        Task<ProductResponseDTO> UpdateAsync(int id,UpdateProductDTO dTO);
        Task DeleteAsync(int id);
        Task<List<ProductResponseDTO>> GetLowStockAsync(int threshold);
        Task<List<CategoryResponseDTO>> GetCategoriesAsync(int productId);
    }
}
