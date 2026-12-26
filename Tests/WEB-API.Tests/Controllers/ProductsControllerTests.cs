using DTOs;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WEB_API.Controllers;
using Xunit;

namespace WEB_API.Tests.Controllers
{
    public class ProductsControllerTests
    {
        private readonly Mock<IProductService> _productServiceMock = new();
        private readonly ProductsController _controller;

        private static readonly ProductsDto GoldRing = new(1, "Gold ring", "gold", 300m, 1);

        public ProductsControllerTests()
        {
            _controller = new ProductsController(_productServiceMock.Object);
        }

        [Fact]
        public async Task Search_AnyQuery_ReturnsOkWithServicePage()
        {
            var query = new ProductSearchQuery { Page = 2, PageSize = 5, Description = "gold" };
            var page = new PagedResult<ProductsDto>(new[] { GoldRing }, 6);
            _productServiceMock.Setup(s => s.GetProducts(query)).ReturnsAsync(page);

            var response = await _controller.Search(query);

            var okResult = Assert.IsType<OkObjectResult>(response.Result);
            Assert.Same(page, okResult.Value);
        }

        [Fact]
        public async Task GetById_ExistingProduct_ReturnsOkWithProduct()
        {
            _productServiceMock.Setup(s => s.GetProduct(1)).ReturnsAsync(GoldRing);

            var response = await _controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(response.Result);
            Assert.Equal(GoldRing, okResult.Value);
        }

        [Fact]
        public async Task GetById_MissingProduct_ReturnsNotFound()
        {
            _productServiceMock.Setup(s => s.GetProduct(99)).ReturnsAsync((ProductsDto?)null);

            var response = await _controller.GetById(99);

            Assert.IsType<NotFoundResult>(response.Result);
        }

        [Fact]
        public async Task Create_ValidProduct_ReturnsCreatedWithNewId()
        {
            var newProduct = GoldRing with { Id = 0 };
            _productServiceMock.Setup(s => s.AddProduct(newProduct)).ReturnsAsync(ServiceResult<ProductsDto>.Success(GoldRing));

            var response = await _controller.Create(newProduct);

            var createdResult = Assert.IsType<CreatedAtActionResult>(response.Result);
            Assert.Equal(GoldRing.Id, createdResult.RouteValues?["id"]);
            Assert.Equal(GoldRing, createdResult.Value);
        }

        [Fact]
        public async Task Create_UnknownCategory_ReturnsBadRequest()
        {
            _productServiceMock.Setup(s => s.AddProduct(GoldRing)).ReturnsAsync(ServiceResult<ProductsDto>.Invalid("unknown category"));

            var response = await _controller.Create(GoldRing);

            Assert.Equal(400, StatusCodeOf.Result(response));
        }

        [Theory]
        [InlineData(ServiceStatus.Success, 204)]
        [InlineData(ServiceStatus.NotFound, 404)]
        [InlineData(ServiceStatus.Invalid, 400)]
        public async Task Update_ServiceOutcome_ReturnsMatchingStatus(ServiceStatus outcome, int expectedStatus)
        {
            _productServiceMock.Setup(s => s.UpdateProduct(1, GoldRing)).ReturnsAsync(new ServiceResult(outcome, "error"));

            var response = await _controller.Update(1, GoldRing);

            Assert.Equal(expectedStatus, StatusCodeOf.Result(response));
        }

        [Theory]
        [InlineData(ServiceStatus.Success, 204)]
        [InlineData(ServiceStatus.NotFound, 404)]
        [InlineData(ServiceStatus.Conflict, 409)]
        public async Task Delete_ServiceOutcome_ReturnsMatchingStatus(ServiceStatus outcome, int expectedStatus)
        {
            _productServiceMock.Setup(s => s.DeleteProduct(1)).ReturnsAsync(new ServiceResult(outcome, "error"));

            var response = await _controller.Delete(1);

            Assert.Equal(expectedStatus, StatusCodeOf.Result(response));
        }
    }
}
