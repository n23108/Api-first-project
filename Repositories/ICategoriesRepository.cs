using Entities;
using   DTOs;

namespace Repositories
{
    public interface ICategoriesRepository
    {
        Task AddCategory(CategoriesDto category);
        Task<IEnumerable<CategoriesDto>> GetAllCategories();
        Task<CategoriesDto> GetCategory(int id);
        Task UpdateCategory(int id, CategoriesDto updateCategoryDetails);
    }
}