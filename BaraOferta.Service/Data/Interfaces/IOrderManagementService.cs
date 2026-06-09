using BaraOferta.Shared.Wrappers;

namespace BaraOferta.Service.Data.Interfaces
{
    public interface IOrderManagementService
    {
        Task<ResponseAPI<bool>> RemoveOrderItemAsync(Guid orderItemId);
        Task<ResponseAPI<bool>> CancelOrderAsync(Guid orderId);
    }
}
