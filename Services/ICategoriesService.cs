using DTOs;

namespace Services
{
    public interface ICategoriesService
    {
        Task<IEnumerable<CategoriesDto>> GetAllCategories();
        Task<CategoriesDto?> GetCategory(int id);
        Task<CategoriesDto> AddCategory(CategoriesDto newCategory);
        Task<ServiceResult> UpdateCategory(int id, CategoriesDto updatedCategory);
        Task<ServiceResult> DeleteCategory(int id);
    }
}
