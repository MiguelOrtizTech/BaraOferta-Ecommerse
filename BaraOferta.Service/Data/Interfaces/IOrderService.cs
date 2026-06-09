using BaraOferta.Shared.Models.DTO.Enums;
using BaraOferta.Shared.Models.DTO.Order;
using BaraOferta.Shared.Models.DTO.OrderItem;
using BaraOferta.Shared.Wrappers;

namespace BaraOferta.Service.Data.Interfaces
{
    public interface IOrderService
    {
        Task<ResponseAPI<OrderItemDTO>> AddProductToCartAsync(OrderItemInsertDTO orderItemInsertDTO, OrderStatusEnum orderStatusEnum);
    }
}
