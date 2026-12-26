using DTOs;
using Moq;
using Repositories;
using Services;
using Xunit;

namespace WEB_API.Tests.Services
{
    public class OrdersServiceTests
    {
        private readonly Mock<IOrdersRepository> _ordersRepositoryMock = new();
        private readonly Mock<IUserRepository> _userRepositoryMock = new();
        private readonly Mock<IOrderTotalCalculator> _totalCalculatorMock = new();
        private readonly OrdersService _service;

        private static readonly DateOnly Today = new(2026, 12, 7);
        private static readonly OrderRequestDto Request = new(2, new List<OrderItemRequestDto> { new(3, 2) });
        private static readonly OrderResponseDto SavedOrder =
            new(1, 2, Today, new List<OrderItemResponseDto> { new(10, 3, 2) }, 600m);

        public OrdersServiceTests()
        {
            _service = new OrdersService(
                _ordersRepositoryMock.Object,
                _userRepositoryMock.Object,
                _totalCalculatorMock.Object,
                new FixedTimeProvider(Today));
        }

        [Fact]
        public async Task AddOrder_UnknownUser_ReturnsInvalidWithoutSaving()
        {
            _userRepositoryMock.Setup(r => r.GetUserById(2)).ReturnsAsync((UserResponseDto?)null);

            var result = await _service.AddOrder(Request);

            Assert.Equal(ServiceStatus.Invalid, result.Status);
            _ordersRepositoryMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task AddOrder_UnknownProduct_ReturnsInvalidWithoutSaving()
        {
            GivenUserExists();
            _totalCalculatorMock.Setup(c => c.CalculateTotal(Request.OrderItems)).ReturnsAsync((decimal?)null);

            var result = await _service.AddOrder(Request);

            Assert.Equal(ServiceStatus.Invalid, result.Status);
            _ordersRepositoryMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task AddOrder_ValidOrder_SavesWithTodayAndCalculatedTotal()
        {
            GivenUserExists();
            _totalCalculatorMock.Setup(c => c.CalculateTotal(Request.OrderItems)).ReturnsAsync(600m);
            _ordersRepositoryMock.Setup(r => r.AddOrder(Request, Today, 600m)).ReturnsAsync(SavedOrder);

            var result = await _service.AddOrder(Request);

            Assert.Equal(ServiceStatus.Success, result.Status);
            Assert.Equal(SavedOrder, result.Value);
        }

        [Fact]
        public async Task ReplaceOrder_MissingOrder_ReturnsNotFound()
        {
            _ordersRepositoryMock.Setup(r => r.OrderExists(99)).ReturnsAsync(false);

            var result = await _service.ReplaceOrder(99, Request);

            Assert.Equal(ServiceStatus.NotFound, result.Status);
        }

        [Fact]
        public async Task ReplaceOrder_ValidOrder_ReplacesWithCalculatedTotal()
        {
            _ordersRepositoryMock.Setup(r => r.OrderExists(1)).ReturnsAsync(true);
            GivenUserExists();
            _totalCalculatorMock.Setup(c => c.CalculateTotal(Request.OrderItems)).ReturnsAsync(600m);

            var result = await _service.ReplaceOrder(1, Request);

            Assert.Equal(ServiceStatus.Success, result.Status);
            _ordersRepositoryMock.Verify(r => r.ReplaceOrder(1, Request, 600m), Times.Once);
        }

        [Theory]
        [InlineData(true, ServiceStatus.Success)]
        [InlineData(false, ServiceStatus.NotFound)]
        public async Task DeleteOrder_RepositoryOutcome_ReturnsMatchingStatus(bool wasDeleted, ServiceStatus expected)
        {
            _ordersRepositoryMock.Setup(r => r.DeleteOrder(1)).ReturnsAsync(wasDeleted);

            var result = await _service.DeleteOrder(1);

            Assert.Equal(expected, result.Status);
        }

        private void GivenUserExists() =>
            _userRepositoryMock.Setup(r => r.GetUserById(2)).ReturnsAsync(new UserResponseDto(2, "nomi", "Nomi", "Halperin"));

        private sealed class FixedTimeProvider : TimeProvider
        {
            private readonly DateTimeOffset _now;

            public FixedTimeProvider(DateOnly today) => _now = new DateTimeOffset(today.ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);

            public override DateTimeOffset GetUtcNow() => _now;
            public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
        }
    }
}
