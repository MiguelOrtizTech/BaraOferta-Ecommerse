using AutoMapper;
using BaraOferta.Service.Data.Interfaces;
using BaraOferta.Shared.Models;
using BaraOferta.Shared.Models.DTO.Category;

namespace BaraOferta.Service.Data.Repositories
{
    public class CategoryRepository : RepositoryDelete<Category, CategoryDTO, CategoryInsertDTO, CategoryUpdateDTO, CategoryDeleteDTO>, ICategoryRepository
    {

        public CategoryRepository(BaraOfertaDbContext context, IMapper mapper) : base(context, mapper) { }
    }
}
