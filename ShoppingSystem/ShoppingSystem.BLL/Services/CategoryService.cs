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
        public async Task<CategoryResponseDTO> CreateAsync(CreateCategoryDTO dto)
        {
            // Check Duplicates
            var exists = _context.Categories
                .Any(c => c.Name == dto.Name);

            if (exists)
                throw new InvalidOperationException("Category already exists.");


            // Map CreateRequestDTO to Entity
            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description
            };

            // Add Entity To DB
            await _context.Categories.AddAsync(category);

            // Save In DB
            await _context.SaveChangesAsync();

            // Map Entity To ResponseDTO
            return new CategoryResponseDTO
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };
        }      
        public async Task<List<CategoryResponseDTO>> GetAllAsync()
        {
            var categories = 
                await _context.Categories.AsNoTracking().ToListAsync();

            return categories.Select(x => new CategoryResponseDTO
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description

            }).ToList();
        }
        public async Task<CategoryResponseDTO> GetByIdAsync(int id)
        {
            var category =
                await _context.Categories.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (category == null)
                return null;

            return new CategoryResponseDTO()
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };
        }

    }
}
