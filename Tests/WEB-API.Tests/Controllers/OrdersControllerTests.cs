using DTOs;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WEB_API.Controllers;
using Xunit;

namespace WEB_API.Tests.Controllers
{
    public class OrdersControllerTests
    {
        private readonly Mock<IOrdersService> _ordersServiceMock = new();
        private readonly OrdersController _controller;

        private static readonly OrderRequestDto Request = new(2, new List<OrderItemRequestDto> { new(3, 2) });
        private static readonly OrderResponseDto SavedOrder =
            new(1, 2, new DateOnly(2026, 12, 1), new List<OrderItemResponseDto> { new(10, 3, 2) }, 600m);

        public OrdersControllerTests()
        {
            _controller = new OrdersController(_ordersServiceMock.Object);
        }

        [Fact]
        public async Task GetAll_OrdersExist_ReturnsOkWithAll()
        {
            var orders = new List<OrderResponseDto> { SavedOrder };
            _ordersServiceMock.Setup(s => s.GetAllOrders()).ReturnsAsync(orders);

            var response = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(response.Result);
            Assert.Equal(orders, okResult.Value);
        }

        [Fact]
        public async Task GetById_ExistingOrder_ReturnsOkWithOrder()
        {
            _ordersServiceMock.Setup(s => s.GetOrder(1)).ReturnsAsync(SavedOrder);

            var response = await _controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(response.Result);
            Assert.Equal(SavedOrder, okResult.Value);
        }

        [Fact]
        public async Task GetById_MissingOrder_ReturnsNotFound()
        {
            _ordersServiceMock.Setup(s => s.GetOrder(99)).ReturnsAsync((OrderResponseDto?)null);

            var response = await _controller.GetById(99);

            Assert.IsType<NotFoundResult>(response.Result);
        }

        [Fact]
        public async Task Create_ValidOrder_ReturnsCreatedWithServerAssignedId()
        {
            _ordersServiceMock.Setup(s => s.AddOrder(Request)).ReturnsAsync(ServiceResult<OrderResponseDto>.Success(SavedOrder));

            var response = await _controller.Create(Request);

            var createdResult = Assert.IsType<CreatedAtActionResult>(response.Result);
            Assert.Equal(nameof(OrdersController.GetById), createdResult.ActionName);
            Assert.Equal(SavedOrder.Id, createdResult.RouteValues?["id"]);
            Assert.Equal(SavedOrder, createdResult.Value);
        }

        [Fact]
        public async Task Create_InvalidOrder_ReturnsBadRequest()
        {
            _ordersServiceMock.Setup(s => s.AddOrder(Request)).ReturnsAsync(ServiceResult<OrderResponseDto>.Invalid("unknown product"));

            var response = await _controller.Create(Request);

            Assert.Equal(400, StatusCodeOf.Result(response));
        }

        [Theory]
        [InlineData(ServiceStatus.Success, 204)]
        [InlineData(ServiceStatus.NotFound, 404)]
        [InlineData(ServiceStatus.Invalid, 400)]
        public async Task Replace_ServiceOutcome_ReturnsMatchingStatus(ServiceStatus outcome, int expectedStatus)
        {
            _ordersServiceMock.Setup(s => s.ReplaceOrder(1, Request)).ReturnsAsync(new ServiceResult(outcome, "error"));

            var response = await _controller.Replace(1, Request);

            Assert.Equal(expectedStatus, StatusCodeOf.Result(response));
        }

        [Theory]
        [InlineData(ServiceStatus.Success, 204)]
        [InlineData(ServiceStatus.NotFound, 404)]
        public async Task Delete_ServiceOutcome_ReturnsMatchingStatus(ServiceStatus outcome, int expectedStatus)
        {
            _ordersServiceMock.Setup(s => s.DeleteOrder(1)).ReturnsAsync(new ServiceResult(outcome));

            var response = await _controller.Delete(1);

            Assert.Equal(expectedStatus, StatusCodeOf.Result(response));
        }
    }
}
