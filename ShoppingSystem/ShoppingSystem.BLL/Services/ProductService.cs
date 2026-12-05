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
        public ProductService(
            ILogger<ProductService> logger,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IValidator<CreateProductDTO> validator)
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
            throw new NotImplementedException();
        }
        public async Task<ProductResponseDTO> UpdateAsync(int id, UpdateProductDTO dTO)
        {
            throw new NotImplementedException();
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
