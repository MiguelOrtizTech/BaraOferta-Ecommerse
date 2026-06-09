using BaraOferta.Service.Data.Interfaces;
using BaraOferta.Shared.Models.DTO.Enums;
using BaraOferta.Shared.Models.DTO.Payment;
using BaraOferta.Shared.Wrappers;

namespace BaraOferta.Service.Data.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ResponseAPI<PaymentDTO>> PayOrder(Guid orderId)
        {
            decimal amount = 0;
            var order = await _unitOfWork.OrderRepository.GetByIdAsync(orderId);
            if (!order.Success || order.Data == null)
                return new ResponseAPI<PaymentDTO>("Ocurrió un error al obtener la orden");

            var activeItems = order.Data.Items.Where(i => i.IsActive).ToList();
            if (!activeItems.Any())
                return new ResponseAPI<PaymentDTO>("La orden no tiene productos activos", 400, false);

            foreach (var item in activeItems)
            {
                var stockCheck = await _unitOfWork.ProductRepository.ValidateProductStock(item.ProductId, item.Quantity);
                if (!stockCheck.Success)
                    return new ResponseAPI<PaymentDTO>($"Stock insuficiente para {item.Product.Name}", 400, false);

                var stockUpdate = await _unitOfWork.ProductRepository.UpdateProductStock(item.ProductId, item.Quantity);
                if (!stockUpdate.Success)
                    return new ResponseAPI<PaymentDTO>($"Error al actualizar el stock de {item.Product.Name}", 400, false);

                item.IsActive = false;
                amount += item.TotalPrice;
            }

            order.Data.Status = OrderStatusEnum.Pagada;
            var updateOrder = await _unitOfWork.OrderRepository.UpdatePayStatusOrder(orderId);
            if (!updateOrder.Success)
                return new ResponseAPI<PaymentDTO>("Error al actualizar el estado de la orden");

            var payment = await _unitOfWork.PaymentRepository.CreatePayment(orderId, amount);
            if (!payment.Success)
                return new ResponseAPI<PaymentDTO>("Ocurrió un error al registrar el pago");

            await _unitOfWork.CompleteAsync(); 
            return new ResponseAPI<PaymentDTO>(payment.Data!, "Pago creado correctamente", 200);
        }

    }
}
