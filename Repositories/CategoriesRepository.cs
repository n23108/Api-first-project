using AutoMapper;
using DTOs;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class CategoriesRepository : ICategoriesRepository
    {
        private readonly ManagementDbContext _dbContext;
        private readonly IMapper _mapper;

        public CategoriesRepository(ManagementDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategoriesDto>> GetAllCategories()
        {
            var categories = await _dbContext.Categories.AsNoTracking().ToListAsync();
            return _mapper.Map<IEnumerable<CategoriesDto>>(categories);
        }

        public async Task<CategoriesDto?> GetCategory(int id)
        {
            var category = await _dbContext.Categories.FindAsync(id);
            return category == null ? null : _mapper.Map<CategoriesDto>(category);
        }

        public async Task<bool> CategoryExists(int id)
        {
            return await _dbContext.Categories.AnyAsync(c => c.Id == id);
        }

        public async Task<bool> HasProducts(int id)
        {
            return await _dbContext.Products.AnyAsync(p => p.CategoryId == id);
        }

        public async Task<CategoriesDto> AddCategory(CategoriesDto newCategory)
        {
            var category = _mapper.Map<Category>(newCategory);
            await _dbContext.Categories.AddAsync(category);
            await _dbContext.SaveChangesAsync();
            return _mapper.Map<CategoriesDto>(category);
        }

        public async Task<bool> UpdateCategory(int id, CategoriesDto updatedCategory)
        {
            var category = await _dbContext.Categories.FindAsync(id);
            if (category == null)
            {
                return false;
            }

            _mapper.Map(updatedCategory, category);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCategory(int id)
        {
            var category = await _dbContext.Categories.FindAsync(id);
            if (category == null)
            {
                return false;
            }

            _dbContext.Categories.Remove(category);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
