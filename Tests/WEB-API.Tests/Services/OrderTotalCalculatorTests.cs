using DTOs;
using Moq;
using Repositories;
using Services;
using Xunit;

namespace WEB_API.Tests.Services
{
    public class OrderTotalCalculatorTests
    {
        private readonly Mock<IProductRepository> _productRepositoryMock = new();
        private readonly OrderTotalCalculator _calculator;

        public OrderTotalCalculatorTests()
        {
            _calculator = new OrderTotalCalculator(_productRepositoryMock.Object);
        }

        [Fact]
        public async Task CalculateTotal_KnownProducts_SumsPriceTimesQuantity()
        {
            SetPrices(new Dictionary<int, decimal> { [1] = 100m, [2] = 50m });
            var items = new[] { new OrderItemRequestDto(1, 2), new OrderItemRequestDto(2, 3) };

            var total = await _calculator.CalculateTotal(items);

            Assert.Equal(350m, total);
        }

        [Fact]
        public async Task CalculateTotal_UnknownProduct_ReturnsNull()
        {
            SetPrices(new Dictionary<int, decimal> { [1] = 100m });
            var items = new[] { new OrderItemRequestDto(1, 1), new OrderItemRequestDto(99, 1) };

            var total = await _calculator.CalculateTotal(items);

            Assert.Null(total);
        }

        [Fact]
        public async Task CalculateTotal_NoItems_ReturnsZero()
        {
            SetPrices(new Dictionary<int, decimal>());

            var total = await _calculator.CalculateTotal(Array.Empty<OrderItemRequestDto>());

            Assert.Equal(0m, total);
        }

        private void SetPrices(Dictionary<int, decimal> prices) =>
            _productRepositoryMock.Setup(r => r.GetPrices(It.IsAny<IEnumerable<int>>())).ReturnsAsync(prices);
    }
}
