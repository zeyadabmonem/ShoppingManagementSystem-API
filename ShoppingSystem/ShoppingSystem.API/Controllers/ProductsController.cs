using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingSystem.BLL.DTOs.Products;
using ShoppingSystem.BLL.Interfaces;

namespace ShoppingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _productService.GetAllAsync();

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _productService.GetByIdAsync(id);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDTO dto)
        {
            var product = await _productService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.Id },
                product);
        }
       
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id,UpdateProductDTO dto)
        {
            var product = await _productService.UpdateAsync(id,dto);

            return Ok(product);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id) 
        {
            await _productService.DeleteAsync(id);

            return NoContent();
        }


        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStock([FromQuery] int threshold)
        {
            var result = await _productService.GetLowStockAsync(threshold);

            return Ok(result);
        }
    

        [HttpGet("{id:int}/categories")]
        public async Task<IActionResult> GetCategories(int id)
        {
            var result = await _productService.GetCategoriesAsync(id);

            return Ok(result);
        }
    

    
    }
}
