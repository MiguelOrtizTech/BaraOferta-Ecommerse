using BaraOferta.Service.Data.Interfaces;
using BaraOferta.Shared.Models.DTO.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaraOferta.Service.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        protected readonly IProductRepository _productRepository;

        public ProductController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _productRepository.GetAllPagedAsync(pageNumber, pageSize);
            return StatusCode(result.StatusCode, result);
        }
        [HttpGet("with-categories")]
        public async Task<IActionResult> GetAllWithCategories([FromQuery] string? generalFilter, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _productRepository.GetAllWithCategoriesAsync(pageNumber, pageSize, generalFilter);
            return StatusCode(result.StatusCode, result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _productRepository.GetByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductInsertDTO productInsertDTO)
        {
            var result = await _productRepository.CreateEntityAsync(productInsertDTO);
            return StatusCode(result.StatusCode, result);
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ProductUpdateDTO productUpdateDTO)
        {
            var result = await _productRepository.UpdateEntityAsync(id, productUpdateDTO);
            return StatusCode(result.StatusCode, result);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id, [FromBody] ProductDeleteDTO productDeleteDTO)
        {
            var result = await _productRepository.DeleteEntityAsync(id, productDeleteDTO);
            return StatusCode(result.StatusCode, result);
        }
    }
}
