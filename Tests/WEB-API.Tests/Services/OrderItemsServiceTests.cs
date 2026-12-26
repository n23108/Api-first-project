using DTOs;
using Moq;
using Repositories;
using Services;
using Xunit;

namespace WEB_API.Tests.Services
{
    public class OrderItemsServiceTests
    {
        private const int OrderId = 1;

        private readonly Mock<IOrderItemsRepository> _orderItemsRepositoryMock = new();
        private readonly Mock<IOrdersRepository> _ordersRepositoryMock = new();
        private readonly Mock<IOrderTotalCalculator> _totalCalculatorMock = new();
        private readonly OrderItemsService _service;

        private static readonly OrderItemRequestDto Request = new(3, 2);
        private static readonly OrderItemResponseDto SavedItem = new(10, 3, 2);

        public OrderItemsServiceTests()
        {
            _service = new OrderItemsService(
                _orderItemsRepositoryMock.Object,
                _ordersRepositoryMock.Object,
                _totalCalculatorMock.Object);
        }

        [Fact]
        public async Task GetOrderItems_MissingOrder_ReturnsNotFound()
        {
            _ordersRepositoryMock.Setup(r => r.OrderExists(99)).ReturnsAsync(false);

            var result = await _service.GetOrderItems(99);

            Assert.Equal(ServiceStatus.NotFound, result.Status);
        }

        [Fact]
        public async Task GetOrderItems_ExistingOrder_ReturnsItsItems()
        {
            var items = new List<OrderItemResponseDto> { SavedItem };
            _ordersRepositoryMock.Setup(r => r.OrderExists(OrderId)).ReturnsAsync(true);
            _orderItemsRepositoryMock.Setup(r => r.GetOrderItems(OrderId)).ReturnsAsync(items);

            var result = await _service.GetOrderItems(OrderId);

            Assert.Equal(ServiceStatus.Success, result.Status);
            Assert.Equal(items, result.Value);
        }

        [Fact]
        public async Task AddOrderItem_MissingOrder_ReturnsNotFoundWithoutSaving()
        {
            _ordersRepositoryMock.Setup(r => r.OrderExists(99)).ReturnsAsync(false);

            var result = await _service.AddOrderItem(99, Request);

            Assert.Equal(ServiceStatus.NotFound, result.Status);
            _orderItemsRepositoryMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task AddOrderItem_UnknownProduct_ReturnsInvalidWithoutSaving()
        {
            _ordersRepositoryMock.Setup(r => r.OrderExists(OrderId)).ReturnsAsync(true);
            GivenProductIsUnknown();

            var result = await _service.AddOrderItem(OrderId, Request);

            Assert.Equal(ServiceStatus.Invalid, result.Status);
            _orderItemsRepositoryMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task AddOrderItem_ValidItem_SavesAndRecalculatesOrderTotal()
        {
            _ordersRepositoryMock.Setup(r => r.OrderExists(OrderId)).ReturnsAsync(true);
            GivenEveryTotalIs(600m);
            _orderItemsRepositoryMock.Setup(r => r.AddOrderItem(OrderId, Request)).ReturnsAsync(SavedItem);
            _orderItemsRepositoryMock.Setup(r => r.GetOrderItems(OrderId)).ReturnsAsync(new[] { SavedItem });

            var result = await _service.AddOrderItem(OrderId, Request);

            Assert.Equal(ServiceStatus.Success, result.Status);
            Assert.Equal(SavedItem, result.Value);
            _ordersRepositoryMock.Verify(r => r.UpdateTotal(OrderId, 600m), Times.Once);
        }

        [Fact]
        public async Task UpdateOrderItem_MissingItem_ReturnsNotFoundWithoutRecalculating()
        {
            GivenEveryTotalIs(600m);
            _orderItemsRepositoryMock.Setup(r => r.UpdateOrderItem(OrderId, 99, Request)).ReturnsAsync(false);

            var result = await _service.UpdateOrderItem(OrderId, 99, Request);

            Assert.Equal(ServiceStatus.NotFound, result.Status);
            _ordersRepositoryMock.Verify(r => r.UpdateTotal(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
        }

        [Fact]
        public async Task UpdateOrderItem_ExistingItem_UpdatesAndRecalculatesOrderTotal()
        {
            GivenEveryTotalIs(600m);
            _orderItemsRepositoryMock.Setup(r => r.UpdateOrderItem(OrderId, 10, Request)).ReturnsAsync(true);
            _orderItemsRepositoryMock.Setup(r => r.GetOrderItems(OrderId)).ReturnsAsync(new[] { SavedItem });

            var result = await _service.UpdateOrderItem(OrderId, 10, Request);

            Assert.Equal(ServiceStatus.Success, result.Status);
            _ordersRepositoryMock.Verify(r => r.UpdateTotal(OrderId, 600m), Times.Once);
        }

        [Fact]
        public async Task DeleteOrderItem_ExistingItem_DeletesAndRecalculatesOrderTotal()
        {
            GivenEveryTotalIs(0m);
            _orderItemsRepositoryMock.Setup(r => r.DeleteOrderItem(OrderId, 10)).ReturnsAsync(true);
            _orderItemsRepositoryMock.Setup(r => r.GetOrderItems(OrderId)).ReturnsAsync(Array.Empty<OrderItemResponseDto>());

            var result = await _service.DeleteOrderItem(OrderId, 10);

            Assert.Equal(ServiceStatus.Success, result.Status);
            _ordersRepositoryMock.Verify(r => r.UpdateTotal(OrderId, 0m), Times.Once);
        }

        [Fact]
        public async Task DeleteOrderItem_MissingItem_ReturnsNotFound()
        {
            _orderItemsRepositoryMock.Setup(r => r.DeleteOrderItem(OrderId, 99)).ReturnsAsync(false);

            var result = await _service.DeleteOrderItem(OrderId, 99);

            Assert.Equal(ServiceStatus.NotFound, result.Status);
        }

        private void GivenEveryTotalIs(decimal total) =>
            _totalCalculatorMock.Setup(c => c.CalculateTotal(It.IsAny<IEnumerable<OrderItemRequestDto>>())).ReturnsAsync(total);

        private void GivenProductIsUnknown() =>
            _totalCalculatorMock.Setup(c => c.CalculateTotal(It.IsAny<IEnumerable<OrderItemRequestDto>>())).ReturnsAsync((decimal?)null);
    }
}
