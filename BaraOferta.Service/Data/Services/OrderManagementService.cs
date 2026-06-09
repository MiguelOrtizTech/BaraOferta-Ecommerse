using BaraOferta.Service.Data.Interfaces;
using BaraOferta.Shared.Models.DTO.Enums;
using BaraOferta.Shared.Wrappers;

namespace BaraOferta.Service.Data.Services
{
    public class OrderManagementService : IOrderManagementService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderManagementService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ResponseAPI<bool>> RemoveOrderItemAsync(Guid orderItemId)
        {
            var item = await _unitOfWork.OrderItemRepository.GetByIdAsync(orderItemId);
            if (item?.Data == null) return new ResponseAPI<bool>("No se encontro el Id del producto",400, false) ;

            item.Data.IsActive = false;

            var order = await _unitOfWork.OrderRepository.GetByIdAsync(item.Data.OrderId);
            if (order?.Data == null) return new ResponseAPI<bool>("No se encontro el Id de la orden", 400, false);

            if (!order.Data.Items.Any(i => i.IsActive))
            {
                order.Data.Status = OrderStatusEnum.PendienteProceso;
            }

            await _unitOfWork.CompleteAsync();
            return new ResponseAPI<bool>("Producto eliminado del carrito correctamente", 200, true);
        }

        public async Task<ResponseAPI<bool>> CancelOrderAsync(Guid orderId)
        {
            var order = await _unitOfWork.OrderRepository.GetByIdAsync(orderId);
            if (order?.Data == null) return new ResponseAPI<bool>("No se encontro el Id de la orden", 400, false);

            foreach (var item in order.Data.Items)
            {
                item.IsActive = false;
            }

            if (order.Data.Status == OrderStatusEnum.Enviada ||
                order.Data.Status == OrderStatusEnum.EnPreparacion ||
                order.Data.Status == OrderStatusEnum.Pagada)
            {
                order.Data.Status = OrderStatusEnum.Cancelada;
            }
            else
            {
                order.Data.Status = OrderStatusEnum.PendienteProceso;
            }

            await _unitOfWork.CompleteAsync();
            return new ResponseAPI<bool>("Orden cancelada correctamente", 200, true);
        }

    }

}
