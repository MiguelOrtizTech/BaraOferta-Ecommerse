using AutoMapper;
using BaraOferta.Service.Data.Interfaces;
using BaraOferta.Shared.Interfaces;
using BaraOferta.Shared.Wrappers;

namespace BaraOferta.Service.Data.Repositories
{
    public class RepositoryDelete<TEntity,TGet,TInsert,TUpdate,TDelete>: Repository<TEntity, TGet, TInsert, TUpdate>, ISoftDelete<TDelete> where TEntity : class, IDelete
        where TGet : class
        where TInsert : class
        where TUpdate : class
        where TDelete : class
    {
        public RepositoryDelete(BaraOfertaDbContext context, IMapper mapper) : base(context, mapper) { }

        public async Task<ResponseAPI<bool>> DeleteEntityAsync(Guid id, TDelete delete)
        {
            var existingEntity = await _dbSet.FindAsync(id);

            if (existingEntity == null)
            {
                return new ResponseAPI<bool>("No se encontro el registro", 404, false);
            }
            
            if(existingEntity is IDeleteWithRowVersion entityWithRowVersion && delete is IDeleteWithRowVersion deleteDTO)
            {
                if (!entityWithRowVersion.RowVersion.SequenceEqual(deleteDTO.RowVersion))
                {
                    return new ResponseAPI<bool>("La entidad fue modificada por otro proceso", 409, false);
                }

                entityWithRowVersion.IsActive = false;
            }
            else if(existingEntity is IDelete entity)
            {
                entity.IsActive = false;
            }
            else
            {
                return new ResponseAPI<bool>("Eliminacion logica no soportada", 400, false);
            }

            await _context.SaveChangesAsync();
            return new ResponseAPI<bool>(true, "Elemento eliminado exitosamente", 200);

        }
    }
}
