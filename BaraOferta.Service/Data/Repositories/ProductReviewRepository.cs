using AutoMapper;
using BaraOferta.Service.Data.Interfaces;
using BaraOferta.Shared.Models;
using BaraOferta.Shared.Models.DTO.ApplicationUser;
using BaraOferta.Shared.Models.DTO.ProductReview;
using BaraOferta.Shared.Models.DTO.ShippingAddress;
using BaraOferta.Shared.Wrappers;
using Microsoft.EntityFrameworkCore;

namespace BaraOferta.Service.Data.Repositories
{
    public class ProductReviewRepository : RepositoryDelete<ProductReview, ProductReviewDTO,  ProductReviewInsertDTO, ProductReviewUpdateDTO, ProductReviewDeleteDTO>, IProductReviewRepository
    {
        private readonly HttpContextAccessor _httpContextAccessor;

        public ProductReviewRepository(BaraOfertaDbContext context, IMapper mapper, HttpContextAccessor httpContextAccessor) : base(context, mapper)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private string? GetCurrentUserId()
        {
            return _httpContextAccessor.HttpContext?.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        }

        public async Task<PagedResponse<List<ProductReviewDTO>>> GetReviewsByProductIdAsync(Guid idProduct, int pageNumber, int pageSize)
        {
            var totalRecords = await _dbSet
                .Where(p => p.ProductId == idProduct)
                .CountAsync();

            var data = await _dbSet
                .AsNoTracking()
                .Where(p => p.ProductId == idProduct)
                .Join(_context.Users,
                    review => review.UserId,
                    user => user.Id,
                    (review, user) => new
                    {
                        review.Id,
                        review.Comment,
                        review.Rating,
                        review.CreatedAt,
                        review.ProductId,
                        review.UserId,
                        UserFullName = user.FullName
                    })
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();


            if (!data.Any())
                return new PagedResponse<List<ProductReviewDTO>>("No existen datos", 400, false);

            var mappedData = data.Select(x => new ProductReviewDTO
            {
                Id = x.Id,
                Comment = x.Comment,
                Rating = x.Rating,
                CreatedAt = x.CreatedAt,
                ProductId = x.ProductId,
                UserId = x.UserId,
                User = new ApplicationUserDTO
                {
                    FullName = x.UserFullName
                }
            }).ToList();


            return new PagedResponse<List<ProductReviewDTO>>(mappedData, pageNumber, pageSize, totalRecords);

        }

        public async Task<ResponseAPI<ProductReviewDTO>> CreateProductReviewWithUserId(ProductReviewInsertDTO insertDTO)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return new ResponseAPI<ProductReviewDTO>("Usuario no autenticado", 401, false);

            insertDTO.UserId = userId;

            var entity = _mapper.Map<ProductReview>(insertDTO);

            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();

            var dto = _mapper.Map<ProductReviewDTO>(entity);

            return new ResponseAPI<ProductReviewDTO>(dto, "Comentario agregado correctamente", 200);
        }
    }
}
