using BaraOferta.Service.Data.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaraOferta.Service.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderManagementService _orderManagementService;

        public OrderController(IOrderManagementService orderManagementService)
        {
            _orderManagementService = orderManagementService;
        }

        [HttpPost("remove-from-cart")]
        public async Task<IActionResult> RemoveItemFromCart([FromBody]Guid orderItemId)
        {
            var result = await _orderManagementService.RemoveOrderItemAsync(orderItemId);

            return StatusCode(result.StatusCode, result);
        }
        [HttpPost("cancel-order")]
        public async Task<IActionResult> CancelOrder([FromBody]Guid orderId)
        {
            var result = await _orderManagementService.CancelOrderAsync(orderId);

            return StatusCode(result.StatusCode, result);
        }
    }
}
