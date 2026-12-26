using DTOs;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WEB_API.Controllers;
using Xunit;

namespace WEB_API.Tests.Controllers
{
    public class CategoriesControllerTests
    {
        private readonly Mock<ICategoriesService> _categoriesServiceMock = new();
        private readonly CategoriesController _controller;

        private static readonly CategoriesDto Rings = new(1, "Rings");

        public CategoriesControllerTests()
        {
            _controller = new CategoriesController(_categoriesServiceMock.Object);
        }

        [Fact]
        public async Task GetAll_CategoriesExist_ReturnsOkWithAll()
        {
            var categories = new List<CategoriesDto> { Rings, new(2, "Necklaces") };
            _categoriesServiceMock.Setup(s => s.GetAllCategories()).ReturnsAsync(categories);

            var response = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(response.Result);
            Assert.Equal(categories, okResult.Value);
        }

        [Fact]
        public async Task GetById_ExistingCategory_ReturnsOkWithCategory()
        {
            _categoriesServiceMock.Setup(s => s.GetCategory(1)).ReturnsAsync(Rings);

            var response = await _controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(response.Result);
            Assert.Equal(Rings, okResult.Value);
        }

        [Fact]
        public async Task GetById_MissingCategory_ReturnsNotFound()
        {
            _categoriesServiceMock.Setup(s => s.GetCategory(99)).ReturnsAsync((CategoriesDto?)null);

            var response = await _controller.GetById(99);

            Assert.IsType<NotFoundResult>(response.Result);
        }

        [Fact]
        public async Task Create_ValidCategory_ReturnsCreatedWithNewId()
        {
            var newCategory = new CategoriesDto(0, "Rings");
            _categoriesServiceMock.Setup(s => s.AddCategory(newCategory)).ReturnsAsync(Rings);

            var response = await _controller.Create(newCategory);

            var createdResult = Assert.IsType<CreatedAtActionResult>(response.Result);
            Assert.Equal(nameof(CategoriesController.GetById), createdResult.ActionName);
            Assert.Equal(Rings.Id, createdResult.RouteValues?["id"]);
            Assert.Equal(Rings, createdResult.Value);
        }

        [Theory]
        [InlineData(ServiceStatus.Success, 204)]
        [InlineData(ServiceStatus.NotFound, 404)]
        public async Task Update_ServiceOutcome_ReturnsMatchingStatus(ServiceStatus outcome, int expectedStatus)
        {
            _categoriesServiceMock.Setup(s => s.UpdateCategory(1, Rings)).ReturnsAsync(new ServiceResult(outcome));

            var response = await _controller.Update(1, Rings);

            Assert.Equal(expectedStatus, StatusCodeOf.Result(response));
        }

        [Theory]
        [InlineData(ServiceStatus.Success, 204)]
        [InlineData(ServiceStatus.NotFound, 404)]
        [InlineData(ServiceStatus.Conflict, 409)]
        public async Task Delete_ServiceOutcome_ReturnsMatchingStatus(ServiceStatus outcome, int expectedStatus)
        {
            _categoriesServiceMock.Setup(s => s.DeleteCategory(1)).ReturnsAsync(new ServiceResult(outcome, "error"));

            var response = await _controller.Delete(1);

            Assert.Equal(expectedStatus, StatusCodeOf.Result(response));
        }
    }
}
