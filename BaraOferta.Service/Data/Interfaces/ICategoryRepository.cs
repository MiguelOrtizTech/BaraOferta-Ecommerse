using BaraOferta.Shared.Models.DTO.Category;

namespace BaraOferta.Service.Data.Interfaces
{
    public interface ICategoryRepository : IRepository<CategoryDTO, CategoryInsertDTO,  CategoryUpdateDTO>, ISoftDelete<CategoryDeleteDTO>
    {
    }
}
