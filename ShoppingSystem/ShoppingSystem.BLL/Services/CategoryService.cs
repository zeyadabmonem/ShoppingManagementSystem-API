using Microsoft.EntityFrameworkCore;
using ShoppingSystem.BLL.DTOs.Categories;
using ShoppingSystem.BLL.Interfaces;
using ShoppingSystem.DAL.Data;
using ShoppingSystem.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.BLL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;
        public CategoryService(AppDbContext context)
        {
            this._context = context;
        }
        async Task<CategoryResponseDTO> CreateAsync(CreateCategoryDTO dto)
        {
            // Check Duplicates
            var  exists = _context.Categories
                .Any(c => c.Name == dto.Name);

            if (exists)
                throw new InvalidOperationException("Category already exists.");


            // Map RequestDTO to Entity
            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description
            };

            // Add Entity To DB
            await _context.Categories.AddAsync(category);

            // Map Entity To ResponseDTO
            return new CategoryResponseDTO
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };
        }

        Task<CategoryResponseDTO> ICategoryService.CreateAsync(CreateCategoryDTO dto)
        {
            return CreateAsync(dto);
        }
    }
}
