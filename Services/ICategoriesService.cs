using Entities;
using DTOs;
namespace Services
{
    public interface ICategoriesService
    {
        Task AddCategory(CategoriesDto category);
        Task<IEnumerable<CategoriesDto>> GetAllCategories();
        Task<CategoriesDto> GetCategory(int id);
        Task UpdateCategory(int id, CategoriesDto updateCategoryDetails);
    }
}