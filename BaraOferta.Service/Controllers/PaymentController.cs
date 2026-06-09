using BaraOferta.Service.Data.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BaraOferta.Service.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("pay")]
        public async Task<IActionResult> Pay([FromBody]Guid orderId)
        {
            if (orderId == Guid.Empty)
                return BadRequest("ID de orden inválido");

            var result = await _paymentService.PayOrder(orderId);

            return StatusCode(result.StatusCode, result);
        }

    }
}
