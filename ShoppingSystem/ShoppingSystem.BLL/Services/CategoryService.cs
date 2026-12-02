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

        public async Task<CategoryResponseDTO> UpdateAsync(int id, UpdateCategoryDTO dto)
        {
            // Check If Exist
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return null;

            // Check New Name To avoid Duplication
            var duplicateExists =
                await _context.Categories
                .AnyAsync(x => x.Name == dto.Name && x.Id != id);

            if (duplicateExists)
                throw new InvalidOperationException("Category name already exists.");

            // UpdateRequestDTO To entity
            category.Name = dto.Name;
            category.Description = dto.Description;

            // Save In DB
            await _context.SaveChangesAsync();

            // Entity To ResponseDTO 
            return new CategoryResponseDTO
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            // Find in DB and Check If Exists
            var category = 
                await _context.Categories.FindAsync(id);

            if (category == null)
                return false;

            // Check if has products and throw Exception if yes
            var hasProducts = await _context.ProductCategories
                .AnyAsync(pc => pc.CategoryId == id);

            if (hasProducts)
                throw new InvalidOperationException("Cannot delete a category linked to products.");

            // Remove entity from DB
            _context.Categories.Remove(category);

            // Save Changes In DB
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
