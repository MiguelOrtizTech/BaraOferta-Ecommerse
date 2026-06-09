using AutoMapper;
using BaraOferta.Service.Data.Interfaces;
using BaraOferta.Shared.Models;
using BaraOferta.Shared.Models.DTO.Enums;
using BaraOferta.Shared.Models.DTO.Payment;
using BaraOferta.Shared.Wrappers;

namespace BaraOferta.Service.Data.Repositories
{
    public class PaymentRepository : Repository<Payment, PaymentDTO, PaymentInsertDTO, PaymentUpdateDTO>, IPaymentRepository
    {
        public PaymentRepository(BaraOfertaDbContext context, IMapper mapper) : base(context, mapper) { }

        public async Task<ResponseAPI<PaymentDTO>> CreatePayment(Guid orderId, decimal amount)
        {
            PaymentInsertDTO paymentInsertDTO = new PaymentInsertDTO {
                OrderId = orderId,
                Status = PaymentStatusEnum.Paid,
                Amount = amount,
                PaidAt = DateTime.Today
            };

            var paymentInsertion = _mapper.Map<Payment>(paymentInsertDTO);

            var result = _dbSet.Add(paymentInsertion);

            var mappedData = _mapper.Map<PaymentDTO>(paymentInsertion);

            return new ResponseAPI<PaymentDTO>(mappedData, "Pago resgitrado correctamente");

        }
    }
}
