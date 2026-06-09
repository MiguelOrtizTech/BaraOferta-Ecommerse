using AutoMapper;
using BaraOferta.Service.Data.Interfaces;
using BaraOferta.Shared.Models;
using BaraOferta.Shared.Models.DTO.OrderItem;
using BaraOferta.Shared.Models.DTO.Product;
using BaraOferta.Shared.Wrappers;
using Microsoft.EntityFrameworkCore;

namespace BaraOferta.Service.Data.Repositories
{
    public class OrderItemRepository : RepositoryDelete<OrderItem, OrderItemDTO, OrderItemInsertDTO, OrderItemUpdateDTO, OrderItemDeleteDTO>, IOrderItemRepository
    {
        public OrderItemRepository(BaraOfertaDbContext context, IMapper mapper) : base(context, mapper) { }

        public async Task<PagedResponse<List<OrderItemDTO>>> GetOrderItemByOrderAsync(Guid idOrder, int pageNumber, int pageSize)
        {
            var totalRecords = await _dbSet
                .Where(x => x.OrderId == idOrder)
                .CountAsync();

            var data = await _dbSet
                .AsNoTracking()
                .Where(x => x.OrderId == idOrder)
                .Include(o => o.Product)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            if (!data.Any())
                return new PagedResponse<List<OrderItemDTO>>("No hay datos por mostrar", 400, false);

            var mappedData = _mapper.Map<List<OrderItemDTO>>(data);

            return new PagedResponse<List<OrderItemDTO>>(mappedData, pageNumber, pageSize, totalRecords);
            
        }
        public async Task<ResponseAPI<OrderItemDTO>> CreateOrderItem(Guid idOrder, ProductDTO product, OrderItemInsertDTO orderItemInsertDTO)
        {

            var orderItem = new OrderItemInsertDTO
            {
                OrderId = idOrder,
                Quantity = orderItemInsertDTO.Quantity,
                UnitPrice = product.Price,
                ProductId = product.Id

            };

            var entity = _mapper.Map<OrderItem>(orderItem);
            await _dbSet.AddAsync(entity);

            var dto = _mapper.Map<OrderItemDTO>(entity);

            return new ResponseAPI<OrderItemDTO>(dto, "Item creado exitosamente", 200);
        }

    }
}
