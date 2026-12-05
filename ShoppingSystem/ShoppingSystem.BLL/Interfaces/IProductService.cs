using ShoppingSystem.BLL.DTOs.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.BLL.Interfaces
{
    public interface IProductService
    {
        Task<ProductResponseDTO> CreateAsync(CreateProductDTO dTO);
        Task<List<ProductResponseDTO>> GetAllAsync();
        Task<ProductResponseDTO> GetByIdAsync(int id);
        Task<ProductResponseDTO> UpdateAsync(int id,UpdateProductDTO dTO);
        Task<ProductResponseDTO> DeleteAsync(int id);
        Task<List<ProductResponseDTO>> GetLowStockAsync();
    }
}
