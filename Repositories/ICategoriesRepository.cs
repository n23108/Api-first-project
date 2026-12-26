using DTOs;

namespace Repositories
{
    public interface ICategoriesRepository
    {
        Task<IEnumerable<CategoriesDto>> GetAllCategories();
        Task<CategoriesDto?> GetCategory(int id);
        Task<bool> CategoryExists(int id);
        Task<bool> HasProducts(int id);
        Task<CategoriesDto> AddCategory(CategoriesDto newCategory);
        Task<bool> UpdateCategory(int id, CategoriesDto updatedCategory);
        Task<bool> DeleteCategory(int id);
    }
}
