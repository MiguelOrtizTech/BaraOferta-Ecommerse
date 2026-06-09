using BaraOferta.Service.Data;
using BaraOferta.Service.Data.Interfaces;
using BaraOferta.Shared.Models.DTO.ProductReview;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BaraOferta.Service.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProductReviewController : ControllerBase
    {
        private readonly IProductReviewRepository _productReviewRepository;

        public ProductReviewController(IProductReviewRepository productReviewRepository)
        {
            _productReviewRepository = productReviewRepository;
        }

        [HttpGet("ByProduct/{id}")]
        public async Task<IActionResult> GetAllProductReviews(Guid id, int pageNumber, int pageSize)
        {
            var result = await _productReviewRepository.GetReviewsByProductIdAsync(id, pageNumber, pageSize);

            return StatusCode(result.StatusCode, result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _productReviewRepository.GetByIdAsync(id);

            return StatusCode(result.StatusCode, result);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductReviewInsertDTO insertDTO)
        {
            var result = await _productReviewRepository.CreateProductReviewWithUserId(insertDTO);

            return StatusCode(result.StatusCode, result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ProductReviewUpdateDTO updateDTO)
        {
            var result = await _productReviewRepository.UpdateEntityAsync(id, updateDTO);

            return StatusCode(result.StatusCode, result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id, [FromBody] ProductReviewDeleteDTO deleteDTO)
        {
            var result = await _productReviewRepository.DeleteEntityAsync(id, deleteDTO);

            return StatusCode(result.StatusCode, result);
        }


    }
}
