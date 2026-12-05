using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ShoppingSystem.BLL.DTOs.Products;
using ShoppingSystem.BLL.Exceptions;
using ShoppingSystem.BLL.Interfaces;
using ShoppingSystem.DAL.Entities;
using ShoppingSystem.DAL.UnitOfWork.Interfaces;

namespace ShoppingSystem.BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateProductDTO> _createValidator;
        private readonly IValidator<UpdateProductDTO> _updateValidator;
        private readonly ILogger<ProductService> _logger;
        public ProductService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IValidator<CreateProductDTO> createValidator,
            IValidator<UpdateProductDTO> updateValidator,
            ILogger<ProductService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _logger = logger;
        }

        public async Task<List<ProductResponseDTO>> GetAllAsync()
        {
            _logger.LogInformation("Getting all products.");

            var products = await _unitOfWork.Products.GetAllAsync();

            return _mapper.Map<List<ProductResponseDTO>>(products);
        }
        public async Task<ProductResponseDTO> GetByIdAsync(int id)
        {
            _logger.LogInformation("Getting product with ID: {ProductId}", id);

            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product is null)
            {
                throw new NotFoundException($"Product with ID {id} was not found.");
            }

            return _mapper.Map<ProductResponseDTO>(product);
        }
        public async Task<ProductResponseDTO> CreateAsync(CreateProductDTO dto)
        {
            _logger.LogInformation("Creating a new product.");

            var validationResult = await _createValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                throw new FluentValidation.ValidationException(
                    validationResult.Errors
                );
            }

            var normalizedSku = dto.SKU.Trim();

            var skuExists = await _unitOfWork.Products
                .ExistsAsync(p => p.SKU == normalizedSku);

            if (skuExists)
            {
                throw new ConflictException(
                    $"A product with SKU '{normalizedSku}' already exists."
                );
            }

            var product = _mapper.Map<Product>(dto);

            product.SKU = normalizedSku;

            await _unitOfWork.Products.AddAsync(product);

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Product created successfully with ID: {ProductId}",
                product.Id
            );

            return _mapper.Map<ProductResponseDTO>(product);
        }
        public async Task<ProductResponseDTO> UpdateAsync(int id,UpdateProductDTO dto)
        {
            _logger.LogInformation("Updating product with ID: {ProductId}", id);

            var validationResult = await _updateValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                throw new FluentValidation.ValidationException(
                    validationResult.Errors
                );
            }

            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product is null)
            {
                throw new NotFoundException($"Product with ID {id} was not found.");
            }

            var normalizedSku = dto.SKU.Trim();

            var skuExists = await _unitOfWork.Products.ExistsAsync(
                p => p.SKU == normalizedSku && p.Id != id
            );

            if (skuExists)
            {
                throw new ConflictException(
                    $"A product with SKU '{normalizedSku}' already exists."
                );
            }

            _mapper.Map(dto, product);

            product.SKU = normalizedSku;

            _unitOfWork.Products.Update(product);

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Product with ID: {ProductId} updated successfully.",
                id
            );

            return _mapper.Map<ProductResponseDTO>(product);
        }
        public async Task DeleteAsync(int id)
        {
            _logger.LogInformation("Deleting product with ID: {ProductId}", id);

            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product is null)
            {
                throw new NotFoundException($"Product with ID {id} was not found.");
            }

            _unitOfWork.Products.Delete(product);

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Product with ID: {ProductId} deleted successfully.",
                id
            );
        }
        public async Task<List<ProductResponseDTO>> GetLowStockAsync(int threshold)
        {
            if (threshold < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(threshold),
                    "Threshold cannot be negative."
                );
            }

            _logger.LogInformation(
                "Getting products with quantity less than or equal to {Threshold}.",
                threshold
            );

            var products = await _unitOfWork.Products
                .GetLowStockProductsAsync(threshold);

            return _mapper.Map<List<ProductResponseDTO>>(products);
        }
    }

}
