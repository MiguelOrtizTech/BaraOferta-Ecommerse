using AutoMapper;
using BaraOferta.Service.Data.Interfaces;
using BaraOferta.Shared.Models;
using BaraOferta.Shared.Models.DTO.Enums;
using BaraOferta.Shared.Models.DTO.Order;
using BaraOferta.Shared.Wrappers;
using Microsoft.EntityFrameworkCore;

namespace BaraOferta.Service.Data.Repositories
{
    public class OrderRepository : Repository<Order, OrderDTO, OrderInsertDTO, OrderUpdateDTO>, IOrderRepository
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public OrderRepository(BaraOfertaDbContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor) : base(context, mapper)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string? GetCurrentUserId()
        {
            return _httpContextAccessor.HttpContext?.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        }

        public async Task<PagedResponse<List<OrderDTO>>> GetOrderByUser(int pageNumber, int pageSize)
        {
            var userId = GetCurrentUserId();

            var totalRecords = await _dbSet
                .Where(x => x.UserId == userId)
                .CountAsync();

            var data = await _dbSet
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            if (!data.Any())
                return new PagedResponse<List<OrderDTO>>("No existen datos", 400, false);

            var mappedData = _mapper.Map<List<OrderDTO>>(data);

            return new PagedResponse<List<OrderDTO>>(mappedData, pageNumber, pageSize, totalRecords);
        }
        public async Task<ResponseAPI<OrderDTO>> CreateOrder(OrderInsertDTO orderInsertDTO)
        {

            orderInsertDTO.UserId = GetCurrentUserId();

            if (orderInsertDTO.UserId == null)
            {
                return new ResponseAPI<OrderDTO>("Usuario no autenticado", 400, false);
            }
            orderInsertDTO.OrderDate = DateTime.Now;

            var mappedData = _mapper.Map<Order>(orderInsertDTO);

            await _dbSet.AddAsync(mappedData);

            var dto = _mapper.Map<OrderDTO>(mappedData);

            return new ResponseAPI<OrderDTO>(dto, "Orden creada correctamente", 200);
        }

        public async Task<ResponseAPI<OrderDTO>> CheckAndUpdateExistingOrderStatus(OrderStatusEnum orderStatus)
        {
            var userId = GetCurrentUserId();
            var existingOrder = await _dbSet.FirstOrDefaultAsync(x =>
                (x.Status == "Carrito" || x.Status == "PendienteProceso") && x.UserId == userId);
            if (existingOrder == null)
            {
                return new ResponseAPI<OrderDTO>("No existe una orden en carrito o en espera", 200, false);
            }
            existingOrder.Status = orderStatus.ToString();
            _context.Update(existingOrder);

            var mappedData = _mapper.Map<OrderDTO>(existingOrder);

            return new ResponseAPI<OrderDTO>(mappedData, "Si existe una orden en espera", 200);
        }

        public async Task<ResponseAPI<OrderDTO>> UpdatePayStatusOrder(Guid orderId)
        {
            var order = await _dbSet.FirstOrDefaultAsync(x => x.Id == orderId);
            if (order == null)
            {
                return new ResponseAPI<OrderDTO>("No se encontro la orden seleccionada", 400, false);
            }

            order.Status = OrderStatusEnum.Pagada.ToString();

            _context.Update(order);

            var mappedData = _mapper.Map<OrderDTO>(order);

            return new ResponseAPI<OrderDTO>(mappedData, "Estatus actualizado correctamente", 200);
        }
    }
}
