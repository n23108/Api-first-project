using DTOs;
using Moq;
using Repositories;
using Services;
using Xunit;

namespace WEB_API.Tests.Services
{
    public class CategoriesServiceTests
    {
        private readonly Mock<ICategoriesRepository> _categoriesRepositoryMock = new();
        private readonly CategoriesService _service;

        private static readonly CategoriesDto Rings = new(1, "Rings");

        public CategoriesServiceTests()
        {
            _service = new CategoriesService(_categoriesRepositoryMock.Object);
        }

        [Fact]
        public async Task GetAllCategories_ReturnsRepositoryResult()
        {
            var categories = new List<CategoriesDto> { Rings };
            _categoriesRepositoryMock.Setup(r => r.GetAllCategories()).ReturnsAsync(categories);

            var result = await _service.GetAllCategories();

            Assert.Equal(categories, result);
        }

        [Fact]
        public async Task AddCategory_ReturnsCreatedCategory()
        {
            var newCategory = Rings with { Id = 0 };
            _categoriesRepositoryMock.Setup(r => r.AddCategory(newCategory)).ReturnsAsync(Rings);

            var result = await _service.AddCategory(newCategory);

            Assert.Equal(Rings, result);
        }

        [Theory]
        [InlineData(true, ServiceStatus.Success)]
        [InlineData(false, ServiceStatus.NotFound)]
        public async Task UpdateCategory_RepositoryOutcome_ReturnsMatchingStatus(bool wasUpdated, ServiceStatus expected)
        {
            _categoriesRepositoryMock.Setup(r => r.UpdateCategory(1, Rings)).ReturnsAsync(wasUpdated);

            var result = await _service.UpdateCategory(1, Rings);

            Assert.Equal(expected, result.Status);
        }

        [Fact]
        public async Task DeleteCategory_CategoryHasProducts_ReturnsConflictWithoutDeleting()
        {
            _categoriesRepositoryMock.Setup(r => r.HasProducts(1)).ReturnsAsync(true);

            var result = await _service.DeleteCategory(1);

            Assert.Equal(ServiceStatus.Conflict, result.Status);
            _categoriesRepositoryMock.Verify(r => r.DeleteCategory(It.IsAny<int>()), Times.Never);
        }

        [Theory]
        [InlineData(true, ServiceStatus.Success)]
        [InlineData(false, ServiceStatus.NotFound)]
        public async Task DeleteCategory_NoProducts_ReturnsRepositoryOutcome(bool wasDeleted, ServiceStatus expected)
        {
            _categoriesRepositoryMock.Setup(r => r.DeleteCategory(1)).ReturnsAsync(wasDeleted);

            var result = await _service.DeleteCategory(1);

            Assert.Equal(expected, result.Status);
        }
    }
}
