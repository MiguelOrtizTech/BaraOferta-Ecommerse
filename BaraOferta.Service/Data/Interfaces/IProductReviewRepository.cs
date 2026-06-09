using BaraOferta.Shared.Models.DTO.ProductReview;
using BaraOferta.Shared.Models.DTO.ShippingAddress;
using BaraOferta.Shared.Wrappers;

namespace BaraOferta.Service.Data.Interfaces
{
    public interface IProductReviewRepository: IRepository<ProductReviewDTO, ProductReviewInsertDTO,  ProductReviewUpdateDTO>, ISoftDelete<ProductReviewDeleteDTO>
    {
        Task<PagedResponse<List<ProductReviewDTO>>> GetReviewsByProductIdAsync(Guid idProduct, int pageNumber, int pageSize);
        Task<ResponseAPI<ProductReviewDTO>> CreateProductReviewWithUserId(ProductReviewInsertDTO insert);

    }
}
