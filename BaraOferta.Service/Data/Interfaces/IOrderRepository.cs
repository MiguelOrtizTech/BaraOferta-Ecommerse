using BaraOferta.Shared.Models.DTO.Enums;
using BaraOferta.Shared.Models.DTO.Order;
using BaraOferta.Shared.Wrappers;

namespace BaraOferta.Service.Data.Interfaces
{
    public interface IOrderRepository : IRepository<OrderDTO, OrderInsertDTO, OrderUpdateDTO>
    {
        Task<PagedResponse<List<OrderDTO>>> GetOrderByUser(int pageNumber, int pageSize);
        Task<ResponseAPI<OrderDTO>> CreateOrder(OrderInsertDTO orderInsertDTO);
        Task<ResponseAPI<OrderDTO>> CheckAndUpdateExistingOrderStatus(OrderStatusEnum orderStatus);
        Task<ResponseAPI<OrderDTO>> UpdatePayStatusOrder(Guid orderId);
    }
}
