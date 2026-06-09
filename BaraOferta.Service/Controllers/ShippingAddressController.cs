using BaraOferta.Service.Data.Interfaces;
using BaraOferta.Shared.Models.DTO.ShippingAddress;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaraOferta.Service.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ShippingAddressController : ControllerBase
    {
        private readonly IShippingAddressRepository _shippingAddressRepository;

        public ShippingAddressController(IShippingAddressRepository shippingAddressRepository)
        {
            _shippingAddressRepository = shippingAddressRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int pageNumber, int pageSize)
        {
            var result =  await _shippingAddressRepository.GetAddressesByUserAsync(pageNumber, pageSize);

            return StatusCode(result.StatusCode, result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _shippingAddressRepository.GetByIdAsync(id);

            return StatusCode(result.StatusCode, result);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ShippingAddressInsertDTO insertDTO)
        {
            var result = await _shippingAddressRepository.CreateShippingAddressAsync(insertDTO);

            return StatusCode(result.StatusCode, result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ShippingAddressUpdateDTO updateDTO)
        {
            var result = await _shippingAddressRepository.UpdateShippingAddressAsync(id, updateDTO);

            return StatusCode(result.StatusCode, result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id, ShippingAddressDeleteDTO deleteDTO)
        {
            var result = await _shippingAddressRepository.DeleteEntityAsync(id, deleteDTO);

            return StatusCode(result.StatusCode, result);
        }


    }
}
