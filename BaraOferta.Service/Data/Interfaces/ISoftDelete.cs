using BaraOferta.Shared.Wrappers;

namespace BaraOferta.Service.Data.Interfaces
{
    public interface ISoftDelete<TDelete> where TDelete : class
    {
        Task<ResponseAPI<bool>> DeleteEntityAsync(Guid id, TDelete entity);
    }
}
