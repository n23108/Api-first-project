using DTOs;
using Entities;
using Repositories;
using Xunit;

namespace WEB_API.IntegrationTests.Repositories
{
    public class CategoriesRepositoryIntegrationTests : DatabaseTestBase
    {
        private readonly CategoriesRepository _repository;

        public CategoriesRepositoryIntegrationTests(TestDatabaseFixture database) : base(database)
        {
            _repository = new CategoriesRepository(RepositoryDbContext, Mapper);
        }

        [Fact]
        public async Task AddCategory_ValidCategory_SavesRowToDatabase()
        {
            var created = await _repository.AddCategory(new CategoriesDto(0, "Rings"));

            var saved = await ReadFromDatabase<Category>(created.Id);
            Assert.Equal("Rings", saved?.CategoryName?.TrimEnd());
        }

        // category_name is nchar(30), so SQL Server pads the value; the API must return it trimmed.
        [Fact]
        public async Task GetAllCategories_RowsExist_ReturnsTrimmedNames()
        {
            var rings = await InsertCategory("Rings");
            var necklaces = await InsertCategory("Necklaces");

            var result = await _repository.GetAllCategories();

            Assert.Equal(new[] { new CategoriesDto(rings.Id, "Rings"), new CategoriesDto(necklaces.Id, "Necklaces") }, result);
        }

        [Fact]
        public async Task GetCategory_ExistingId_ReturnsTrimmedCategory()
        {
            var rings = await InsertCategory("Rings");

            var result = await _repository.GetCategory(rings.Id);

            Assert.Equal(new CategoriesDto(rings.Id, "Rings"), result);
        }

        [Fact]
        public async Task UpdateCategory_ExistingCategory_ChangesRowInDatabase()
        {
            var category = await InsertCategory("Rings");

            var wasUpdated = await _repository.UpdateCategory(category.Id, new CategoriesDto(category.Id, "Bracelets"));

            Assert.True(wasUpdated);
            var updated = await ReadFromDatabase<Category>(category.Id);
            Assert.Equal("Bracelets", updated?.CategoryName?.TrimEnd());
        }

        [Fact]
        public async Task HasProducts_CategoryWithProduct_ReturnsTrue()
        {
            var category = await InsertCategory("Rings");
            await InsertProduct(category.Id);

            Assert.True(await _repository.HasProducts(category.Id));
        }

        [Fact]
        public async Task DeleteCategory_EmptyCategory_RemovesRowFromDatabase()
        {
            var category = await InsertCategory("Rings");

            var wasDeleted = await _repository.DeleteCategory(category.Id);

            Assert.True(wasDeleted);
            Assert.Null(await ReadFromDatabase<Category>(category.Id));
        }
    }
}
