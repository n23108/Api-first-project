using DTOs;
using Entities;
using Repositories;
using Xunit;

namespace WEB_API.Tests.Repositories
{
    public class CategoriesRepositoryTests : IDisposable
    {
        private readonly ManagementDbContext _dbContext = InMemoryDatabase.CreateDbContext();
        private readonly CategoriesRepository _repository;

        public CategoriesRepositoryTests()
        {
            _repository = new CategoriesRepository(_dbContext, InMemoryDatabase.CreateMapper());
        }

        public void Dispose() => _dbContext.Dispose();

        [Fact]
        public async Task AddCategory_ValidCategory_SavesNameAndReturnsNewId()
        {
            var created = await _repository.AddCategory(new CategoriesDto(0, "Rings"));

            var saved = Assert.Single(_dbContext.Categories);
            Assert.Equal("Rings", saved.CategoryName);
            Assert.Equal(new CategoriesDto(saved.Id, "Rings"), created);
        }

        [Fact]
        public async Task GetAllCategories_CategoriesExist_ReturnsAllMapped()
        {
            var rings = await InsertCategory("Rings");
            var necklaces = await InsertCategory("Necklaces");

            var result = await _repository.GetAllCategories();

            Assert.Equal(new[] { new CategoriesDto(rings.Id, "Rings"), new CategoriesDto(necklaces.Id, "Necklaces") }, result);
        }

        [Fact]
        public async Task GetCategory_ExistingId_MapsCategoryNameToName()
        {
            var rings = await InsertCategory("Rings");

            var result = await _repository.GetCategory(rings.Id);

            Assert.Equal(new CategoriesDto(rings.Id, "Rings"), result);
        }

        [Fact]
        public async Task GetCategory_PaddedName_ReturnsTrimmedName()
        {
            var rings = await InsertCategory("Rings     ");

            var result = await _repository.GetCategory(rings.Id);

            Assert.Equal("Rings", result?.Name);
        }

        [Fact]
        public async Task GetCategory_MissingId_ReturnsNull()
        {
            Assert.Null(await _repository.GetCategory(99));
        }

        [Fact]
        public async Task HasProducts_CategoryWithProduct_ReturnsTrue()
        {
            var rings = await InsertCategory("Rings");
            _dbContext.Products.Add(new Product { ProductName = "Ring", CategoryId = rings.Id });
            await _dbContext.SaveChangesAsync();

            Assert.True(await _repository.HasProducts(rings.Id));
        }

        [Fact]
        public async Task UpdateCategory_ExistingCategory_ChangesNameAndReturnsTrue()
        {
            var category = await InsertCategory("Rings");

            var wasUpdated = await _repository.UpdateCategory(category.Id, new CategoriesDto(category.Id, "Bracelets"));

            Assert.True(wasUpdated);
            Assert.Equal("Bracelets", _dbContext.Categories.Single().CategoryName);
        }

        [Fact]
        public async Task UpdateCategory_MissingCategory_ReturnsFalseAndChangesNothing()
        {
            await InsertCategory("Rings");

            var wasUpdated = await _repository.UpdateCategory(99, new CategoriesDto(99, "Bracelets"));

            Assert.False(wasUpdated);
            Assert.Equal("Rings", _dbContext.Categories.Single().CategoryName);
        }

        [Fact]
        public async Task DeleteCategory_ExistingCategory_RemovesIt()
        {
            var category = await InsertCategory("Rings");

            var wasDeleted = await _repository.DeleteCategory(category.Id);

            Assert.True(wasDeleted);
            Assert.Empty(_dbContext.Categories);
        }

        private async Task<Category> InsertCategory(string name)
        {
            var category = new Category { CategoryName = name };
            _dbContext.Categories.Add(category);
            await _dbContext.SaveChangesAsync();
            return category;
        }
    }
}
