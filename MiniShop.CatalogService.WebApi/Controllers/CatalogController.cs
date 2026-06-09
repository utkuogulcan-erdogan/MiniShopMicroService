using Business.Abstract.Services.InternalServices;
using Business.DTO_s;
using Microsoft.AspNetCore.Mvc;

namespace MiniShop.CatalogService.WebApi
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatalogController : ControllerBase
    {
        IProductService _productService;

        public CatalogController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("products")]
        public async Task<IActionResult> GetProducts()
        {
            return Ok(await _productService.GetAllProductsAsync());
        }

        [HttpGet("products/{id}")]
        public async Task<IActionResult> GetProductByIdAsync(Guid id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            return Ok(product);
        }

        [HttpPost("product")]
        public async Task<IActionResult> CreateProductAsync(CreateProductDto createProductDto)
        {
            await _productService.CreateProductAsync(createProductDto);
            return Ok();
        }

        [HttpDelete("products/{id}")]
        public async Task<IActionResult> DeleteProductAsync(Guid id)
        {
            await _productService.DeleteProductAsync(id);
            return Ok();
        }

        [HttpPut("products/{id}")]
        public async Task<IActionResult> UpdateProductAsync(Guid id, UpdateProductDto updateProductDto)
        {
            await _productService.UpdateProductAsync(id, updateProductDto);
            return Ok();
        }

        [HttpPost("products/{productId}/decreaseStock")]
        public async Task<IActionResult> DecreaseStockAsync(Guid productId, DecreaseProductStockDto decreaseProductStockDto)
        {
            await _productService.DecreaseStockAsync(productId, decreaseProductStockDto);
            return Ok();
        }
    }
}