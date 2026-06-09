using BaraOferta.Shared.Models.DTO.OrderItem;
using BaraOferta.Shared.Models.DTO.Product;
using BaraOferta.Shared.Wrappers;

namespace BaraOferta.Service.Data.Interfaces
{
    public interface IOrderItemRepository : IRepository<OrderItemDTO, OrderItemInsertDTO, OrderItemUpdateDTO>, ISoftDelete<OrderItemDeleteDTO>
    {
        Task<PagedResponse<List<OrderItemDTO>>> GetOrderItemByOrderAsync(Guid id, int pageNumber, int pageSize);
        Task<ResponseAPI<OrderItemDTO>> CreateOrderItem(Guid idOrder, ProductDTO product, OrderItemInsertDTO orderItemInsertDTO);
    }
}
