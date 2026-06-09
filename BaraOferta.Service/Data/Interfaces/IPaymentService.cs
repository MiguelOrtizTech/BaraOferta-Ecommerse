using BaraOferta.Shared.Models.DTO.Payment;
using BaraOferta.Shared.Wrappers;

namespace BaraOferta.Service.Data.Interfaces
{
    public interface IPaymentService
    {
        Task<ResponseAPI<PaymentDTO>> PayOrder(Guid orderId);
    }
}
