using AutoMapper;
using BaraOferta.Service.Data.Interfaces;
using BaraOferta.Shared.Wrappers;
using Microsoft.EntityFrameworkCore;

namespace BaraOferta.Service.Data.Repositories
{
    public class Repository<TEntity, TGet, TInsert, TUpdate>: IRepository<TGet, TInsert, TUpdate> where TEntity : class
        where TGet : class
        where TInsert : class
        where TUpdate : class
    {
        protected readonly BaraOfertaDbContext _context;
        protected readonly DbSet<TEntity> _dbSet;
        protected readonly IMapper _mapper;

        public Repository(BaraOfertaDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
            _dbSet = _context.Set<TEntity>();
        }

        public async Task<PagedResponse<List<TGet>>> GetAllPagedAsync(int pageNumber, int pageSize)
        {
            var totalElements = await _dbSet.CountAsync();

            var data = await _dbSet
                .AsNoTracking()
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            if (data.Count == 0)
            {
                return new PagedResponse<List<TGet>>("No hay elementos en la base de datos", 200, true);
            }

            var mappedData = _mapper.Map<List<TGet>>(data);

            return new PagedResponse<List<TGet>>(mappedData, pageNumber, pageSize, totalElements);
        }

        public async Task<ResponseAPI<TGet>> GetByIdAsync(Guid id)
        {
            var elementById = await _dbSet.FindAsync(id);

            if(elementById == null)
            {
                return new ResponseAPI<TGet>("No se encontro el registro", 404, false);
            }
            else
            {
                var mappedElement = _mapper.Map<TGet>(elementById);
                return new ResponseAPI<TGet>(mappedElement, "Elemento encontrado", 200);
            }
        }

        public async Task<ResponseAPI<TInsert>> CreateEntityAsync(TInsert insertDTO)
        {
            var mappedElement = _mapper.Map<TEntity>(insertDTO);
            await _dbSet.AddAsync(mappedElement);
            await _context.SaveChangesAsync();

            return new ResponseAPI<TInsert>(_mapper.Map<TInsert>(mappedElement), "Se ha creado el elemento correctamente", 200);
        }

        public async Task<ResponseAPI<TUpdate>> UpdateEntityAsync(Guid id, TUpdate updateDTO)
        {
            var existingElement = await _dbSet.FindAsync(id);

            if (existingElement == null)
            {
                return new ResponseAPI<TUpdate>("No se encontro el registro", 400, false);
            }
            else
            {
                _mapper.Map(updateDTO, existingElement);
                await _context.SaveChangesAsync();
                return new ResponseAPI<TUpdate>(updateDTO, "Se ha actualizado el elemento correctamente", 200);
            }
        }
    }
}
