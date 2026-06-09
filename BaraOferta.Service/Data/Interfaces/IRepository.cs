using BaraOferta.Shared.Wrappers;

namespace BaraOferta.Service.Data.Interfaces
{
    public interface IRepository<TGet, TInsert,  TUpdate> where TGet : class
    {
        Task<PagedResponse<List<TGet>>> GetAllPagedAsync(int pageNumber, int pageSize);
        Task<ResponseAPI<TGet>> GetByIdAsync(Guid id);
        Task<ResponseAPI<TInsert>> CreateEntityAsync(TInsert entityInsert);
        Task<ResponseAPI<TUpdate>> UpdateEntityAsync(Guid id ,TUpdate entityUpdate);
    }
}
