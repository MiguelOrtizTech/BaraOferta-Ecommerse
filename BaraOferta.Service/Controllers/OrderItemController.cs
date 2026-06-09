using BaraOferta.Service.Data.Interfaces;
using BaraOferta.Shared.Models.DTO.Enums;
using BaraOferta.Shared.Models.DTO.OrderItem;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaraOferta.Service.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrderItemController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderItemController(IOrderService orderService)
        {
            _orderService = orderService;
        }
        [HttpPost("add-to-cart")]
        public async Task<IActionResult> AddToCart([FromBody] OrderItemInsertDTO orderItemInsert)
        {
            var result = await _orderService.AddProductToCartAsync(orderItemInsert, OrderStatusEnum.Carrito);

            return StatusCode(result.StatusCode, result);
        }
        [HttpPost("buy-now")]
        public async Task<IActionResult> BuyNow([FromBody] OrderItemInsertDTO orderItemInsert)
        {
            var result = await _orderService.AddProductToCartAsync(orderItemInsert, OrderStatusEnum.PendientePago);

            return StatusCode(result.StatusCode, result);
        }
    }
}
