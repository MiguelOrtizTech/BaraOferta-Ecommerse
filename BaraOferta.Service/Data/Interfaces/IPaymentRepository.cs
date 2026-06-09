using BaraOferta.Shared.Models.DTO.Payment;
using BaraOferta.Shared.Wrappers;

namespace BaraOferta.Service.Data.Interfaces
{
    public interface IPaymentRepository : IRepository<PaymentDTO, PaymentInsertDTO, PaymentUpdateDTO>
    {
        Task<ResponseAPI<PaymentDTO>> CreatePayment(Guid orderId, decimal amount);

    }
}
