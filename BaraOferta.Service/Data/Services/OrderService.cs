using BaraOferta.Service.Data.Interfaces;
using BaraOferta.Shared.Models.DTO.Enums;
using BaraOferta.Shared.Models.DTO.Order;
using BaraOferta.Shared.Models.DTO.OrderItem;
using BaraOferta.Shared.Models.DTO.Product;
using BaraOferta.Shared.Wrappers;

namespace BaraOferta.Service.Data.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ResponseAPI<OrderItemDTO>> AddProductToCartAsync(OrderItemInsertDTO itemInsertDTO, OrderStatusEnum orderStatus)
        {
            OrderDTO orderDTO = new();
            var shippingId = await _unitOfWork.ShippingAddressRepository.GetShippingAddressIdByUser();
            if (!shippingId.Success)
            {
                return new ResponseAPI<OrderItemDTO>("El usuario no ha registrado una direccion", 400, false);
            }
            var productValidation = await _unitOfWork.ProductRepository.ValidateProductStock(itemInsertDTO.ProductId, itemInsertDTO.Quantity);
            if (!productValidation.Success && productValidation.Data is null)
                return new ResponseAPI<OrderItemDTO>("No se pudo completar la operacion", 400, false);

            ProductDTO product = productValidation.Data;

            var checkOrder = await  _unitOfWork.OrderRepository.CheckAndUpdateExistingOrderStatus(orderStatus);
            if(!checkOrder.Success && checkOrder.Data is not null)
            {
                var orderInsert = new OrderInsertDTO
                {
                    ShippingAddressId = shippingId.Data!,
                    Status = orderStatus
                };

                var orderResponse = await _unitOfWork.OrderRepository.CreateOrder(orderInsert);
                orderDTO = orderResponse.Data!;
            }
            else
            {
                orderDTO = checkOrder.Data!;
            }

            var createItem = await _unitOfWork.OrderItemRepository.CreateOrderItem(orderDTO.Id, product, itemInsertDTO);

            await _unitOfWork.CompleteAsync();

            return new ResponseAPI<OrderItemDTO>(createItem.Data!, $"Producto agregado correctamente", 200);

        }

    }
}
