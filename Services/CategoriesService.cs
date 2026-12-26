using DTOs;
using Repositories;

namespace Services
{
    public class CategoriesService : ICategoriesService
    {
        private readonly ICategoriesRepository _categoriesRepository;

        public CategoriesService(ICategoriesRepository categoriesRepository)
        {
            _categoriesRepository = categoriesRepository;
        }

        public async Task<IEnumerable<CategoriesDto>> GetAllCategories() => await _categoriesRepository.GetAllCategories();

        public async Task<CategoriesDto?> GetCategory(int id) => await _categoriesRepository.GetCategory(id);

        public async Task<CategoriesDto> AddCategory(CategoriesDto newCategory) => await _categoriesRepository.AddCategory(newCategory);

        public async Task<ServiceResult> UpdateCategory(int id, CategoriesDto updatedCategory)
        {
            var wasUpdated = await _categoriesRepository.UpdateCategory(id, updatedCategory);
            return wasUpdated ? ServiceResult.Success() : ServiceResult.NotFound();
        }

        public async Task<ServiceResult> DeleteCategory(int id)
        {
            if (await _categoriesRepository.HasProducts(id))
            {
                return ServiceResult.Conflict("The category still has products.");
            }

            var wasDeleted = await _categoriesRepository.DeleteCategory(id);
            return wasDeleted ? ServiceResult.Success() : ServiceResult.NotFound();
        }
    }
}
