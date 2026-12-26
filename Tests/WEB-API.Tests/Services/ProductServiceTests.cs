using DTOs;
using Moq;
using Repositories;
using Services;
using Xunit;

namespace WEB_API.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _productRepositoryMock = new();
        private readonly Mock<ICategoriesRepository> _categoriesRepositoryMock = new();
        private readonly ProductService _service;

        private static readonly ProductsDto GoldRing = new(1, "Gold ring", "gold", 300m, 7);

        public ProductServiceTests()
        {
            _service = new ProductService(_productRepositoryMock.Object, _categoriesRepositoryMock.Object);
        }

        [Fact]
        public async Task GetProducts_ReturnsRepositoryPage()
        {
            var query = new ProductSearchQuery();
            var page = new PagedResult<ProductsDto>(new[] { GoldRing }, 1);
            _productRepositoryMock.Setup(r => r.GetProducts(query)).ReturnsAsync(page);

            var result = await _service.GetProducts(query);

            Assert.Same(page, result);
        }

        [Fact]
        public async Task AddProduct_UnknownCategory_ReturnsInvalidWithoutSaving()
        {
            _categoriesRepositoryMock.Setup(r => r.CategoryExists(7)).ReturnsAsync(false);

            var result = await _service.AddProduct(GoldRing);

            Assert.Equal(ServiceStatus.Invalid, result.Status);
            _productRepositoryMock.Verify(r => r.AddProduct(It.IsAny<ProductsDto>()), Times.Never);
        }

        [Fact]
        public async Task AddProduct_KnownCategory_SavesAndReturnsProduct()
        {
            _categoriesRepositoryMock.Setup(r => r.CategoryExists(7)).ReturnsAsync(true);
            _productRepositoryMock.Setup(r => r.AddProduct(GoldRing)).ReturnsAsync(GoldRing);

            var result = await _service.AddProduct(GoldRing);

            Assert.Equal(ServiceStatus.Success, result.Status);
            Assert.Equal(GoldRing, result.Value);
        }

        [Fact]
        public async Task UpdateProduct_UnknownCategory_ReturnsInvalidWithoutUpdating()
        {
            _categoriesRepositoryMock.Setup(r => r.CategoryExists(7)).ReturnsAsync(false);

            var result = await _service.UpdateProduct(1, GoldRing);

            Assert.Equal(ServiceStatus.Invalid, result.Status);
            _productRepositoryMock.Verify(r => r.UpdateProduct(It.IsAny<int>(), It.IsAny<ProductsDto>()), Times.Never);
        }

        [Theory]
        [InlineData(true, ServiceStatus.Success)]
        [InlineData(false, ServiceStatus.NotFound)]
        public async Task UpdateProduct_KnownCategory_ReturnsRepositoryOutcome(bool wasUpdated, ServiceStatus expected)
        {
            _categoriesRepositoryMock.Setup(r => r.CategoryExists(7)).ReturnsAsync(true);
            _productRepositoryMock.Setup(r => r.UpdateProduct(1, GoldRing)).ReturnsAsync(wasUpdated);

            var result = await _service.UpdateProduct(1, GoldRing);

            Assert.Equal(expected, result.Status);
        }

        [Fact]
        public async Task DeleteProduct_ProductInAnOrder_ReturnsConflictWithoutDeleting()
        {
            _productRepositoryMock.Setup(r => r.IsInAnyOrder(1)).ReturnsAsync(true);

            var result = await _service.DeleteProduct(1);

            Assert.Equal(ServiceStatus.Conflict, result.Status);
            _productRepositoryMock.Verify(r => r.DeleteProduct(It.IsAny<int>()), Times.Never);
        }

        [Theory]
        [InlineData(true, ServiceStatus.Success)]
        [InlineData(false, ServiceStatus.NotFound)]
        public async Task DeleteProduct_NotInAnyOrder_ReturnsRepositoryOutcome(bool wasDeleted, ServiceStatus expected)
        {
            _productRepositoryMock.Setup(r => r.DeleteProduct(1)).ReturnsAsync(wasDeleted);

            var result = await _service.DeleteProduct(1);

            Assert.Equal(expected, result.Status);
        }
    }
}
