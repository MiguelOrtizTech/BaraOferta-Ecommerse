using BaraOferta.Shared.Models.DTO.ShippingAddress;
using BaraOferta.Shared.Wrappers;

namespace BaraOferta.Service.Data.Interfaces
{
    public interface IShippingAddressRepository: IRepository<ShippingAddressDTO, ShippingAddressInsertDTO, ShippingAddressUpdateDTO>, ISoftDelete<ShippingAddressDeleteDTO>
    {
        Task<PagedResponse<List<ShippingAddressDTO>>> GetAddressesByUserAsync(int pageNumber, int pageSize);
        Task<ResponseAPI<Guid>> GetShippingAddressIdByUser(); 
        Task<ResponseAPI<ShippingAddressDTO>> CreateShippingAddressAsync(ShippingAddressInsertDTO insertDTO);
        Task<ResponseAPI<ShippingAddressDTO>> UpdateShippingAddressAsync(Guid Id,ShippingAddressUpdateDTO updateDTO);
    }
}
