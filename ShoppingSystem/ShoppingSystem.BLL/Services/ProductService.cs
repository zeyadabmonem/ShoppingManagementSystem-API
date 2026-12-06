using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ShoppingSystem.BLL.DTOs.Categories;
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
            // Log information
            _logger.LogInformation("Creating a new product.");

            // validate input 
            var validationResult = await _createValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                throw new FluentValidation.ValidationException(
                    validationResult.Errors
                );
            }

            // satsfiy Business rule
            var normalizedSku = dto.SKU.Trim();

            var skuExists = await _unitOfWork.Products
                .ExistsAsync(p => p.SKU == normalizedSku);

            if (skuExists)
            {
                throw new ConflictException(
                    $"A product with SKU '{normalizedSku}' already exists."
                );
            }

            // map dto to entity
            var product = _mapper.Map<Product>(dto);

            product.SKU = normalizedSku;

            // add to db [tracked as added by change tracker]
            await _unitOfWork.Products.AddAsync(product);
            
            // save changes in db [actual adding in db]
            await _unitOfWork.SaveChangesAsync();

            // log information
            _logger.LogInformation(
                "Product created successfully with ID: {ProductId}",
                product.Id
            );

            // map entity to dto[api response]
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

            // mapping with old object and update on it {not creating new object}
            _mapper.Map(dto, product);

            product.SKU = normalizedSku;

            // Not important bcz change Tracker already track the entity when product called by {FindAsync} in {GetById}
            //_unitOfWork.Products.Update(product);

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
                throw new FluentValidation.ValidationException(
                "Threshold cannot be negative.");
            }

            _logger.LogInformation(
                "Getting products with quantity less than or equal to {Threshold}.",
                threshold
            );

            var products = await _unitOfWork.Products
                .GetLowStockProductsAsync(threshold);

            return _mapper.Map<List<ProductResponseDTO>>(products);
        }

        public async Task<List<CategoryResponseDTO>> GetCategoriesAsync(int productId)
        {
            // validate input 
            var product = await _unitOfWork.Products.GetByIdAsync(productId);

            if (product is null)
            {
                throw new Exceptions.NotFoundException(
                    $"Product with ID {productId} was not found.");
            }

            // get related categories
            var categories = await _unitOfWork.Products.GetCategoriesByProductIdAsync(productId);

            // map entities to dtos
            return categories.Select(c => new CategoryResponseDTO
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            }).ToList();

        }
    }

}
