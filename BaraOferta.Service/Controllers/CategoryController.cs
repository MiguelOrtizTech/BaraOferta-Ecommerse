using BaraOferta.Service.Data.Interfaces;
using BaraOferta.Shared.Models.DTO.Category;
using BaraOferta.Shared.Wrappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaraOferta.Service.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        protected readonly ICategoryRepository _categoryRepository;

        public CategoryController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int pageNumber, int pageSize)
        {
            var result = await _categoryRepository.GetAllPagedAsync(pageNumber, pageSize);
            return StatusCode(result.StatusCode, result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _categoryRepository.GetByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody]CategoryInsertDTO categoryInsert)
        {
            var result = await _categoryRepository.CreateEntityAsync(categoryInsert);
            return StatusCode(result.StatusCode, result);
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody]CategoryUpdateDTO categoryUpdate)
        {
            var result = await _categoryRepository.UpdateEntityAsync(id, categoryUpdate);
            return StatusCode(result.StatusCode, result);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id, [FromBody] CategoryDeleteDTO categoryDelete)
        {
            var result = await _categoryRepository.DeleteEntityAsync(id, categoryDelete);
            return StatusCode(result.StatusCode, result);
        }
    }
}
