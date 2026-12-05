using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ShoppingSystem.BLL.DTOs.Categories;
using ShoppingSystem.BLL.DTOs.Products;
using ShoppingSystem.BLL.Interfaces;
using ShoppingSystem.DAL.Entities;
using ShoppingSystem.DAL.UnitOfWork.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateProductDTO> _validator;
        private readonly ILogger<ProductService> _logger;

        public ProductService(ILogger<ProductService> logger, IUnitOfWork unitOfWork = null, IMapper mapper = null, IValidator<CreateProductDTO> validator = null)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _validator = validator;
        }
        public Task<List<ProductResponseDTO>> GetAllAsync()
        {
            throw new NotImplementedException();
        }
        public Task<ProductResponseDTO> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
        public async Task<ProductResponseDTO> CreateAsync(CreateProductDTO dTO)
        {
            var validationResult = await _validator.ValidateAsync(dTO);
            
            if (!validationResult.IsValid)
            {
                // Handle validation errors
                Console.WriteLine(validationResult.Errors);
            }
            var product = _mapper.Map<Product>(dTO);
            var response = _mapper.Map<ProductResponseDTO>(Product);
            return response;
        }
        public async Task<ProductResponseDTO> UpdateAsync(int id, UpdateProductDTO dTO)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            var response = _mapper.Map(dTO, product);

            return response;
        }
        public Task<ProductResponseDTO> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
        public Task<List<ProductResponseDTO>> GetLowStockAsync()
        {
            throw new NotImplementedException();
        }

    }
}
