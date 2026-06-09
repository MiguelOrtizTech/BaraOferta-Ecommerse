using AutoMapper;
using BaraOferta.Service.Data.Interfaces;
using BaraOferta.Shared.Models;
using BaraOferta.Shared.Models.DTO.Product;
using BaraOferta.Shared.Wrappers;
using Microsoft.EntityFrameworkCore;

namespace BaraOferta.Service.Data.Repositories
{
    public class ProductRepository: RepositoryDelete<Product, ProductDTO, ProductInsertDTO, ProductUpdateDTO, ProductDeleteDTO>, IProductRepository
    {
        public ProductRepository(BaraOfertaDbContext context, IMapper mapper) : base(context, mapper) { }

        public async Task<PagedResponse<List<ProductDTO>>> GetAllWithCategoriesAsync(int pageNumber, int pageSize, string? generalFilter)
        {
            var query = _dbSet
                .AsNoTracking()
                .Where(p => string.IsNullOrEmpty(generalFilter) || p.Name.ToLower().Contains(generalFilter.ToLower()))
                .Include(p => p.Category);

            var totalRecords = await query.CountAsync();

            var data = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            if (data.Count == 0)
            {
                return new PagedResponse<List<ProductDTO>>("No existen datos en la base de datos", 200, true);
            }

            var mappedData = _mapper.Map<List<ProductDTO>>(data);

            return new PagedResponse<List<ProductDTO>>(mappedData, pageNumber, pageSize, totalRecords);
        }


        public async Task<ResponseAPI<ProductDTO>> ValidateProductStock(Guid productId, int quantityToCompare)
        {
            var existingProduct = await _dbSet.FirstOrDefaultAsync(x => x.Id == productId);
            if(existingProduct == null)
            {
                return new ResponseAPI<ProductDTO>("No existe este producto", 200, false);
            }

            if(existingProduct.Stock < 0 ||  existingProduct.Stock < quantityToCompare)
            {
                return new ResponseAPI<ProductDTO>("No hay suficientes productos en stock", 200, false);
            }

            var mappedData = _mapper.Map<ProductDTO>(existingProduct);

            return new ResponseAPI<ProductDTO>(mappedData, "Si hay suficientes productos en stock", 200);
        }

        public async Task<ResponseAPI<ProductDTO>> UpdateProductStock(Guid productId, int selledQuantity)
        {
            var product = await _dbSet.FirstOrDefaultAsync(x => x.Id == productId);
            if(product == null)
            {
                return new ResponseAPI<ProductDTO>("No se encontro el producto", 400, false);
            }

            product.Stock -= selledQuantity;
            if (product.Stock < 0)
                return new ResponseAPI<ProductDTO>("Stock negativo no permitido", 400, false);

            _dbSet.Update(product);

            var mappedData = _mapper.Map<ProductDTO>(product);

            return new ResponseAPI<ProductDTO>(mappedData, "Stock actualizado correctamente", 200);
        }
    }
}
