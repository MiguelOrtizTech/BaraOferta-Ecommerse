using BaraOferta.Shared.Models.DTO.Product;
using BaraOferta.Shared.Wrappers;

namespace BaraOferta.Service.Data.Interfaces
{
    public interface IProductRepository: IRepository<ProductDTO, ProductInsertDTO, ProductUpdateDTO>, ISoftDelete<ProductDeleteDTO>
    {
        Task<PagedResponse<List<ProductDTO>>> GetAllWithCategoriesAsync(int pageNumber, int pageSize, string? generalFilter);
        Task<ResponseAPI<ProductDTO>> ValidateProductStock(Guid productId, int quantityToCompare);
        Task<ResponseAPI<ProductDTO>> UpdateProductStock(Guid productId, int selledQuantity);
    }
}
